using Rango.Business.DTOs;
using Rango.Business.DTOs.Dishes;
using Rango.Business.Enums;
using Rango.Business.Helpers;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Services;

public class DishesService : IDishesService
{
    private const string PhotosFolder = "dishes";
    private const decimal MaxPrice = 99_999_999.99m;

    /// <summary>Categorias criadas no primeiro uso (mesmas opções da primeira versão do sistema).</summary>
    public static readonly IReadOnlyList<string> DefaultCategories =
    [
        "Entrada", "Principal", "Kids", "Vegano", "Salada", "Massa",
        "Peixes", "Carnes", "Hambúrgueres", "Sobremesas", "Bebidas"
    ];

    private readonly IDishesRepository _dishesRepository;
    private readonly IProductRepository _productRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IPhotoStorage _photoStorage;
    private readonly IDataChangeNotifier _notifier;

    public DishesService(
        IDishesRepository dishesRepository,
        IProductRepository productRepository,
        IRestaurantRepository restaurantRepository,
        IPhotoStorage photoStorage,
        IDataChangeNotifier notifier)
    {
        _notifier = notifier;
        _dishesRepository = dishesRepository;
        _productRepository = productRepository;
        _restaurantRepository = restaurantRepository;
        _photoStorage = photoStorage;
    }

    /// <summary>
    /// Categorias do cardápio, criando as padrão que faltarem. A ordem segue <see cref="DefaultCategories"/>,
    /// com as categorias extras do banco no final.
    /// </summary>
    public async Task<ResponseData<List<Categories>>> GetCategories()
    {
        try
        {
            using var _ = await DbGate.EnterAsync();

            var categories = await _dishesRepository.GetCategoriesAsync();
            var missing = DefaultCategories
                .Where(name => categories.All(c => !string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
                .Select(name => new Categories(name))
                .ToList();

            if (missing.Count > 0)
            {
                await _dishesRepository.AddCategoriesAsync(missing);
                categories = await _dishesRepository.GetCategoriesAsync();
            }

            var ordered = categories
                .OrderBy(c => IndexOfDefault(c.Name))
                .ThenBy(c => c.Name)
                .ToList();
            return ResponseData<List<Categories>>.Success("Categorias carregadas.", ordered);
        }
        catch (Exception ex)
        {
            return ResponseData<List<Categories>>.Fail(ServiceErrors.Friendly(ex, "Não foi possível carregar as categorias do cardápio."));
        }
    }

    public async Task<ResponseData<List<Dishes>>> GetDishes(Guid restaurantId)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();
            var dishes = await _dishesRepository.GetAllByRestaurantAsync(restaurantId);
            return ResponseData<List<Dishes>>.Success("Cardápio carregado.", dishes);
        }
        catch (Exception ex)
        {
            return ResponseData<List<Dishes>>.Fail(ServiceErrors.Friendly(ex, "Não foi possível carregar o cardápio."));
        }
    }

    public async Task<ResponseData<string>> AddDish(DishDto dto)
    {
        string? uploadedKey = null;
        try
        {
            using var _ = await DbGate.EnterAsync();

            var invalid = Validate(dto);
            if (invalid is not null)
                return ResponseData<string>.Fail(invalid);

            var menu = await GetOrCreateMenuAsync(dto.RestaurantId);
            if (menu is null)
                return ResponseData<string>.Fail("Falha ao buscar restaurante associado.");

            if (await _dishesRepository.ExistsWithNameAsync(dto.Name, menu.Id))
                return ResponseData<string>.Fail("Já existe um prato com esse nome no cardápio.");

            uploadedKey = await UploadPhotoAsync(dto.NewPhotoFilePath);

            var dish = new Dishes
            {
                MenuId = menu.Id,
                Name = dto.Name.Trim(),
                Description = NormalizeDescription(dto.Description),
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                IsAvailable = dto.IsAvailable,
                PhotoUrl = uploadedKey,
                CreatedAt = DateTime.Now
            };
            dish.Ingredients = await BuildIngredientsAsync(dish, dto);

            await _dishesRepository.Add(dish);
            _notifier.Notify(DataArea.Dishes);
            return ResponseData<string>.Success("Prato adicionado com sucesso!", null);
        }
        catch (Exception ex)
        {
            await TryDeletePhotoAsync(uploadedKey);
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível salvar o prato. Tente novamente."));
        }
    }

    /// <summary>
    /// Edita o prato: troca a foto (apagando a antiga), substitui os ingredientes que saíram pelos novos
    /// e, se o preço mudou, recalcula o total dos pedidos ainda abertos.
    /// </summary>
    public async Task<ResponseData<string>> UpdateDish(Guid dishId, DishDto dto)
    {
        string? uploadedKey = null;
        try
        {
            using var _ = await DbGate.EnterAsync();

            var invalid = Validate(dto);
            if (invalid is not null)
                return ResponseData<string>.Fail(invalid);

            var dish = await _dishesRepository.GetByIdAsync(dishId);
            if (dish is null || dish.Menu?.RestaurantId != dto.RestaurantId)
                return ResponseData<string>.Fail("Prato não encontrado no cardápio.");

            if (await _dishesRepository.ExistsWithNameAsync(dto.Name, dish.MenuId, dish.Id))
                return ResponseData<string>.Fail("Já existe um prato com esse nome no cardápio.");

            var oldPhoto = dish.PhotoUrl;
            uploadedKey = await UploadPhotoAsync(dto.NewPhotoFilePath);
            if (uploadedKey is not null)
                dish.PhotoUrl = uploadedKey;
            else if (dto.RemovePhoto)
                dish.PhotoUrl = null;

            var priceChanged = dish.Price != dto.Price;
            dish.Name = dto.Name.Trim();
            dish.Description = NormalizeDescription(dto.Description);
            dish.Price = dto.Price;
            dish.CategoryId = dto.CategoryId;
            dish.IsAvailable = dto.IsAvailable;
            dish.UpdatedAt = DateTime.Now;

            dish.Ingredients ??= [];
            dish.Ingredients.RemoveAll(i => !dto.ProductIds.Contains(i.ProductId));
            var newProductIds = dto.ProductIds.Where(id => dish.Ingredients.All(i => i.ProductId != id)).ToList();
            dish.Ingredients.AddRange(await BuildIngredientsAsync(dish, dto with { ProductIds = newProductIds }));

            if (priceChanged)
                foreach (var order in dish.Orders ?? [])
                    if (order.Status != Enums.OrderStatusEnum.CLOSED)
                        order.Total = order.Dishes?.Sum(d => d.Price) ?? 0;

            await _dishesRepository.Update(dish);

            if (oldPhoto is not null && oldPhoto != dish.PhotoUrl)
                await TryDeletePhotoAsync(oldPhoto);

            _notifier.Notify(DataArea.Dishes);
            if (priceChanged)
                _notifier.Notify(DataArea.Orders);
            return ResponseData<string>.Success("Prato editado com sucesso!", null);
        }
        catch (Exception ex)
        {
            await TryDeletePhotoAsync(uploadedKey);
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível editar o prato. Tente novamente."));
        }
    }

    /// <summary>
    /// Exclusão lógica: o prato sai do cardápio e não entra em pedidos novos, mas continua nos pedidos
    /// já registrados (com a foto), preservando o histórico e os totais.
    /// </summary>
    public async Task<ResponseData<string>> DeleteDish(Guid dishId, Guid restaurantId)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();

            var dish = await _dishesRepository.GetByIdAsync(dishId);
            if (dish is null || dish.Menu?.RestaurantId != restaurantId)
                return ResponseData<string>.Fail("Prato não encontrado no cardápio.");

            await _dishesRepository.SoftDelete(dish);
            _notifier.Notify(DataArea.Dishes);
            return ResponseData<string>.Success("Prato removido do cardápio!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível excluir o prato. Tente novamente."));
        }
    }

    #region Helpers

    private async Task<Menus?> GetOrCreateMenuAsync(Guid restaurantId)
    {
        var menu = await _dishesRepository.GetMenuByRestaurantAsync(restaurantId);
        if (menu is not null)
            return menu;

        var restaurant = await _restaurantRepository.GetById(restaurantId);
        if (restaurant is null)
            return null;

        menu = new Menus { RestaurantId = restaurant.Id, Name = $"Cardápio {restaurant.Name}".Trim() };
        await _dishesRepository.AddMenuAsync(menu);
        return menu;
    }

    /// <summary>Ingredientes a partir dos produtos ativos do restaurante; a medida acompanha a do produto no estoque.</summary>
    private async Task<List<DishProducts>> BuildIngredientsAsync(Dishes dish, DishDto dto)
    {
        if (dto.ProductIds.Count == 0)
            return [];

        var products = await _productRepository.GetByIdsAsync(dto.ProductIds, dto.RestaurantId);
        return products
            .Select(p => new DishProducts { DishId = dish.Id, ProductId = p.Id, Quantity = 1, Measure = p.Measure })
            .ToList();
    }

    private async Task<string?> UploadPhotoAsync(string? localFilePath)
    {
        if (string.IsNullOrWhiteSpace(localFilePath))
            return null;
        if (!File.Exists(localFilePath))
            throw new FileNotFoundException("Foto selecionada não foi encontrada.", localFilePath);
        return await _photoStorage.UploadAsync(localFilePath, PhotosFolder);
    }

    /// <summary>Apaga a foto do armazenamento; uma foto órfã não atrapalha o uso, então a falha só vai para o log.</summary>
    private async Task TryDeletePhotoAsync(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return;
        try
        {
            await _photoStorage.DeleteAsync(key);
        }
        catch (Exception ex)
        {
            ServiceErrors.Friendly(ex, string.Empty);
        }
    }

    private static string? Validate(DishDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return "Nome do prato é obrigatório!";
        if (dto.Name.Trim().Length > 255) return "Nome do prato deve ter no máximo 255 caracteres.";
        if (dto.Price <= 0 || dto.Price > MaxPrice) return "Preço do prato inválido.";
        if (dto.CategoryId == Guid.Empty) return "Selecione a categoria do prato.";
        return null;
    }

    private static string? NormalizeDescription(string? description)
        => string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private static int IndexOfDefault(string? name)
    {
        for (var i = 0; i < DefaultCategories.Count; i++)
            if (string.Equals(DefaultCategories[i], name, StringComparison.OrdinalIgnoreCase))
                return i;
        return int.MaxValue;
    }

    #endregion
}
