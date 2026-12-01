using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Rango.App.Helpers;
using Rango.App.Services;
using Rango.Business.DTOs.Dishes;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

/// <summary>Cadastro, edição e visualização de um prato do cardápio.</summary>
public partial class ManageFoodViewModel : ViewModelBase
{
    private const string DefaultPhotoHint = "Arquivos em .png e .jpg (até 15 MB)";
    public const int PreviewWidth = 435;

    private readonly IDishesService _dishesService;
    private readonly IProductsService _productsService;
    private readonly IUserSession _session;

    private Dishes? _pendingEdit;
    private Guid? _editingId;
    private string? _existingPhotoKey;
    private string? _newPhotoFile;
    private bool _removePhoto;
    private List<IngredientOption> _stockProducts = [];

    /// <summary>Disparado quando o prato foi salvo, com o nome do prato.</summary>
    public event Action<string>? Saved;

    /// <summary>Disparado em falhas de validação, foto ou serviço, com a mensagem para o usuário.</summary>
    public event Action<string>? Failed;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Nome do prato é obrigatório!")]
    [MaxLength(255, ErrorMessage = "Máximo de 255 caracteres")]
    private string? _name;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(ManageFoodViewModel), nameof(ValidatePrice))]
    private string? _priceText;

    public ObservableCollection<Categories> Categories { get; } = [];

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Selecione a categoria")]
    private Categories? _selectedCategory;

    [ObservableProperty]
    private bool _isAvailable = true;

    /// <summary>Ingrediente digitado no AutoComplete (ainda não confirmado com 'Enter').</summary>
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(ManageFoodViewModel), nameof(ValidateProductName))]
    private string? _productName;

    /// <summary>Produtos do estoque ainda não usados no prato (itens do AutoComplete).</summary>
    public ObservableCollection<string> AvailableProductNames { get; } = [];

    /// <summary>Ingredientes do prato (exibidos como tags).</summary>
    public ObservableCollection<IngredientOption> SelectedProducts { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhoto))]
    private Bitmap? _photoPreview;

    public bool HasPhoto => PhotoPreview is not null;

    [ObservableProperty]
    private string _photoHint = DefaultPhotoHint;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SubmitButtonText), nameof(FormTitle))]
    private bool _isEditMode;

    /// <summary>Modo visualização (aberto pelo Dashboard): tudo desabilitado.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormTitle), nameof(CanEdit))]
    private bool _isReadOnly;

    /// <summary>Salvando ou processando a foto: evita cliques duplicados.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEdit))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private bool _isBusy;

    public bool CanEdit => !IsReadOnly && !IsBusy;

    public string SubmitButtonText => IsEditMode ? "Editar" : "Adicionar";

    public string FormTitle => IsReadOnly ? "MODO VISUALIZAÇÃO" : IsEditMode ? "Edição de Prato" : "Cadastro de Pratos";

    public bool HasUnsavedData =>
        !IsReadOnly && (
            !string.IsNullOrWhiteSpace(Name) ||
            !string.IsNullOrWhiteSpace(Description) ||
            !string.IsNullOrWhiteSpace(PriceText) ||
            SelectedProducts.Count > 0 ||
            _newPhotoFile is not null);

    public ManageFoodViewModel(IDishesService dishesService, IProductsService productsService, IUserSession session)
    {
        _dishesService = dishesService;
        _productsService = productsService;
        _session = session;
    }

    /// <summary>Guarda o prato a editar/visualizar; é aplicado em <see cref="LoadAsync"/>, depois das listas.</summary>
    public void PrepareEdit(Dishes dish, bool readOnly = false)
    {
        _pendingEdit = dish;
        IsEditMode = true;
        IsReadOnly = readOnly;
    }

    /// <summary>Carrega categorias e produtos do estoque e, se houver, os dados do prato em edição.</summary>
    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var categories = await _dishesService.GetCategories();
            if (!categories.isValid)
            {
                Failed?.Invoke(categories.message);
                return;
            }
            Categories.Clear();
            foreach (var category in categories.data ?? [])
                Categories.Add(category);

            var products = await _productsService.GetProducts(_session.RestaurantId);
            if (!products.isValid)
            {
                Failed?.Invoke(products.message);
                return;
            }
            _stockProducts = (products.data ?? [])
                .Select(p => new IngredientOption(p.Id, p.Name ?? string.Empty))
                .ToList();

            if (_pendingEdit is not null)
                await ApplyEditAsync(_pendingEdit);
            else
                SelectedCategory ??= Categories.FirstOrDefault();

            RefreshAvailableProducts();
            ResetErrorDisplay();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ApplyEditAsync(Dishes dish)
    {
        _editingId = dish.Id;
        _existingPhotoKey = dish.PhotoUrl;

        Name = dish.Name;
        Description = dish.Description;
        PriceText = MoneyText.FormatInput(dish.Price);
        IsAvailable = dish.IsAvailable;
        SelectedCategory = Categories.FirstOrDefault(c => c.Id == dish.CategoryId);

        SelectedProducts.Clear();
        foreach (var ingredient in dish.Ingredients ?? [])
            if (ingredient.Product is { IsDeleted: false } product)
                SelectedProducts.Add(new IngredientOption(product.Id, product.Name ?? string.Empty));

        if (!string.IsNullOrWhiteSpace(dish.PhotoUrl))
        {
            PhotoPreview = await DishPhotoLoader.LoadAsync(dish.PhotoUrl, PreviewWidth);
            PhotoHint = IsReadOnly ? string.Empty : "Clique novamente para alterar a foto.";
        }
    }

    #region Ingredientes

    public bool TryAddProduct(string? productName)
    {
        if (string.IsNullOrWhiteSpace(productName))
            return false;

        var product = _stockProducts.FirstOrDefault(p =>
            string.Equals(p.Name, productName.Trim(), StringComparison.CurrentCultureIgnoreCase));
        if (product is null || SelectedProducts.Any(p => p.Id == product.Id))
            return false;

        SelectedProducts.Add(product);
        ProductName = string.Empty;
        RefreshAvailableProducts();
        return true;
    }

    public void RemoveProduct(IngredientOption product)
    {
        if (IsReadOnly) return;
        SelectedProducts.Remove(product);
        RefreshAvailableProducts();
    }

    private void RefreshAvailableProducts()
    {
        AvailableProductNames.Clear();
        foreach (var product in _stockProducts.Where(p => SelectedProducts.All(s => s.Id != p.Id)))
            AvailableProductNames.Add(product.Name);
    }

    public static ValidationResult? ValidateProductName(string? productName, ValidationContext context)
    {
        if (string.IsNullOrEmpty(productName))
            return ValidationResult.Success;

        var vm = (ManageFoodViewModel)context.ObjectInstance;
        return vm._stockProducts.Any(p => p.Name.Contains(productName, StringComparison.CurrentCultureIgnoreCase))
            ? new ValidationResult("Produto não foi adicionado. Clique 'Enter'")
            : new ValidationResult("Produto digitado não existe no estoque!");
    }

    #endregion

    #region Foto

    /// <summary>Otimiza a foto escolhida (em segundo plano) e mostra a pré-visualização.</summary>
    public async Task SetPhotoAsync(string sourcePath)
    {
        if (IsReadOnly) return;

        var extension = Path.GetExtension(sourcePath).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp"))
        {
            Failed?.Invoke("Formato não suportado. Escolha uma imagem .png ou .jpg.");
            return;
        }

        IsBusy = true;
        try
        {
            var optimized = await Task.Run(() => ImageOptimizer.CreateOptimizedJpeg(sourcePath));
            var preview = await DishPhotoLoader.LoadLocalPreviewAsync(optimized, PreviewWidth);
            if (preview is null)
            {
                Failed?.Invoke("Não foi possível ler a imagem selecionada.");
                return;
            }

            DeleteTempPhoto();
            _newPhotoFile = optimized;
            _removePhoto = false;
            PhotoPreview = preview;
            PhotoHint = $"{Path.GetFileName(sourcePath)} — clique para trocar.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or FileNotFoundException)
        {
            Failed?.Invoke(ex.Message);
        }
        catch (Exception)
        {
            Failed?.Invoke("Não foi possível processar a imagem selecionada.");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void RemovePhoto()
    {
        if (IsReadOnly) return;
        DeleteTempPhoto();
        _removePhoto = _existingPhotoKey is not null;
        PhotoPreview = null;
        PhotoHint = DefaultPhotoHint;
    }

    private void DeleteTempPhoto()
    {
        if (_newPhotoFile is null) return;
        try { File.Delete(_newPhotoFile); } catch { /* arquivo temporário */ }
        _newPhotoFile = null;
    }

    #endregion

    public static ValidationResult? ValidatePrice(string? priceText, ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(priceText))
            return new ValidationResult("Informe o preço");

        var price = MoneyText.TryParse(priceText);
        return price is > 0 and <= MoneyText.MaxValue
            ? ValidationResult.Success
            : new ValidationResult("Preço inválido");
    }

    private bool CanSave() => !IsBusy && !IsReadOnly;

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        ValidateAllAndShowErrors();
        if (HasErrors)
        {
            Failed?.Invoke("Existem campos inválidos ou não preenchidos. Verifique os campos destacados.");
            return;
        }

        IsBusy = true;
        try
        {
            var dto = new DishDto(
                Name: Name!.Trim(),
                Description: Description,
                Price: MoneyText.TryParse(PriceText)!.Value,
                CategoryId: SelectedCategory!.Id,
                IsAvailable: IsAvailable,
                ProductIds: SelectedProducts.Select(p => p.Id).ToList(),
                RestaurantId: _session.RestaurantId,
                NewPhotoFilePath: _newPhotoFile,
                RemovePhoto: _removePhoto);

            var response = _editingId is { } id
                ? await _dishesService.UpdateDish(id, dto)
                : await _dishesService.AddDish(dto);

            if (!response.isValid)
            {
                Failed?.Invoke(response.message);
                return;
            }

            if (_newPhotoFile is not null || _removePhoto)
                DishPhotoLoader.Invalidate(_existingPhotoKey);
            DeleteTempPhoto();
            Saved?.Invoke(dto.Name);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Limpa os campos (na edição, volta aos campos vazios mantendo o prato em edição).</summary>
    public void Clear()
    {
        if (IsReadOnly) return;

        Name = null;
        Description = null;
        PriceText = null;
        IsAvailable = true;
        SelectedCategory = Categories.FirstOrDefault();
        ProductName = null;
        SelectedProducts.Clear();
        RefreshAvailableProducts();
        RemovePhoto();
        ResetErrorDisplay();
    }

    /// <summary>Descarta a foto temporária quando a tela fecha sem salvar.</summary>
    public void Discard() => DeleteTempPhoto();
}

/// <summary>Produto do estoque usado como ingrediente.</summary>
public record IngredientOption(Guid Id, string Name);
