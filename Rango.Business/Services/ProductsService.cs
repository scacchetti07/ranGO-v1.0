using Rango.Business.Settings;
using Rango.Business.Helpers;
using Rango.Business.DTOs;
using Rango.Business.DTOs.Products;
using Rango.Business.Enums;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.Business.Services;
public class ProductsService : IProductsService
{
    private readonly IProductRepository _productRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly ISuppliersRepository _suppliersRepository;
    private readonly IDataChangeNotifier _notifier;

    public ProductsService(
        IProductRepository productRepository,
        IRestaurantRepository restaurantRepository,
        ISuppliersRepository suppliersRepository,
        IDataChangeNotifier notifier)
    {
        _productRepository = productRepository;
        _restaurantRepository = restaurantRepository;
        _suppliersRepository = suppliersRepository;
        _notifier = notifier;
    }

    public async Task<ResponseData<List<Products>>> GetProducts(Guid restaurantId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var products = await _productRepository.GetAllByRestaurantAsync(restaurantId);
            return ResponseData<List<Products>>.Success("Produtos carregados.", products);
        }
        catch (Exception ex)
        {
            return ResponseData<List<Products>>.Fail(ServiceErrors.Friendly(ex, "Não foi possível carregar os produtos do estoque."));
        }
    }

    public async Task<ResponseData<string>> AddProduct(ProductDto dto)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var restaurant = await _restaurantRepository.GetById(dto.RestaurantId);
            if (restaurant is null)
                return ResponseData<string>.Fail("Falha ao buscar restaurante associado.");

            var productAdded = await _productRepository.GetByGtinAsync(dto.Gtin, restaurant.Id);
            if (productAdded != null)
                return ResponseData<string>.Fail("Código GTIN digitado já existe no sistema!");

            Suppliers? supplier = null;
            if (dto.SupplierId is Guid supplierId)
            {
                supplier = await _suppliersRepository.GetByIdAsync(supplierId);
                if (supplier is null || supplier.RestaurantId != restaurant.Id)
                    return ResponseData<string>.Fail("Fornecedor selecionado não foi encontrado.");
            }

            var product = new Products(dto, restaurant, supplier);

            await _productRepository.Add(product);
            _notifier.Notify(DataArea.Products);
            return ResponseData<string>.Success("Produto adicionado com sucesso!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível salvar o produto. Tente novamente."));
        }
    }

    public async Task<ResponseData<string>> UpdateProduct(ProductDto dto)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var product = await _productRepository.GetByGtinAsync(dto.Gtin, dto.RestaurantId);
            if (product is null)
                return ResponseData<string>.Fail("Produto não encontrado no estoque.");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Measure = dto.Measure;
            product.Validity = dto.Validity;
            product.Total = dto.Quantity;
            product.UpdatedAt = DateTime.Now;

            product.Limits ??= [];
            foreach (var limitDto in dto.Limits)
            {
                var limit = product.Limits.FirstOrDefault(l => l.Context == limitDto.Context);
                if (limit is null)
                {
                    product.Limits.Add(new ProductLimits(limitDto, product));
                    continue;
                }
                limit.MinLimit = limitDto.MinValue;
                limit.MaxLimit = limitDto.MaxValue;
            }

            await _productRepository.Update(product);
            _notifier.Notify(DataArea.Products);
            return ResponseData<string>.Success("Produto editado com sucesso!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível editar o produto. Tente novamente."));
        }
    }

    public async Task<ResponseData<string>> DeleteProduct(Guid productId, Guid restaurantId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var product = await _productRepository.GetByIdAsync(productId);
            if (product is null || product.RestaurantId != restaurantId)
                return ResponseData<string>.Fail("Produto não encontrado no estoque.");

            await _productRepository.SoftDelete(product);
            _notifier.Notify(DataArea.Products);
            return ResponseData<string>.Success("Produto removido com sucesso!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível excluir o produto. Tente novamente."));
        }
    }

    public async Task<ResponseData<Products>> WriteOffProduct(Guid productId, decimal amount, Guid restaurantId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            if (amount <= 0)
                return ResponseData<Products>.Fail("Informe uma quantidade maior que zero para quitar.");

            var product = await _productRepository.GetByIdAsync(productId);
            if (product is null || product.RestaurantId != restaurantId)
                return ResponseData<Products>.Fail("Produto não encontrado no estoque.");

            if (amount > product.Total)
                return ResponseData<Products>.Fail(
                    $"A quantidade informada é maior que o estoque atual ({product.Total:N2} {product.Measure}).");

            product.Total -= amount;
            product.UpdatedAt = DateTime.Now;

            await _productRepository.Update(product);
            _notifier.Notify(DataArea.Products);
            return ResponseData<Products>.Success("Produto quitado com sucesso!", product);
        }
        catch (Exception ex)
        {
            return ResponseData<Products>.Fail(ServiceErrors.Friendly(ex, "Não foi possível quitar o produto. Tente novamente."));
        }
    }
}
