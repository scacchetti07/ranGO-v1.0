using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Rango.App.Helpers;
using Rango.App.Services;
using Rango.Business.DTOs;
using Rango.Business.DTOs.Orders;
using Rango.Business.DTOs.Users;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

/// <summary>Cadastro e edição de pedido: mesa, garçom, pratos e detalhes.</summary>
public partial class ManageOrderViewModel : ViewModelBase
{
    private readonly IOrdersService _ordersService;
    private readonly IDishesService _dishesService;
    private readonly IUsersService _usersService;
    private readonly IUserSession _session;

    private Orders? _pendingEdit;
    private List<DishOption> _menuDishes = [];

    /// <summary>Disparado quando o pedido foi salvo, com a mensagem para o popup.</summary>
    public event Action<string>? Saved;

    /// <summary>Disparado quando o pedido foi excluído (modo edição).</summary>
    public event Action<string>? Deleted;

    /// <summary>Disparado em falhas de validação ou serviço, com a mensagem para o usuário.</summary>
    public event Action<string>? Failed;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(ManageOrderViewModel), nameof(ValidateTableNumber))]
    private string? _tableNumber;

    public ObservableCollection<UserListDto> Waiters { get; } = [];

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Selecione o garçom")]
    private UserListDto? _selectedWaiter;

    /// <summary>Prato digitado no AutoComplete (ainda não confirmado com 'Enter').</summary>
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(ManageOrderViewModel), nameof(ValidateDishName))]
    private string? _dishName;

    /// <summary>Pratos disponíveis do cardápio ainda não adicionados (itens do AutoComplete).</summary>
    public ObservableCollection<string> AvailableDishNames { get; } = [];

    /// <summary>Pratos do pedido (exibidos como tags).</summary>
    public ObservableCollection<DishOption> SelectedDishes { get; } = [];

    [ObservableProperty]
    private string? _details;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormTitle), nameof(SubmitButtonText), nameof(SecondaryButtonText))]
    private bool _isEditMode;

    /// <summary>Somente visualização (pedido fechado): campos bloqueados e sem ações de salvar/excluir.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormTitle), nameof(CanEdit))]
    private bool _isReadOnly;

    [ObservableProperty]
    private string _statusText = string.Empty;

    [ObservableProperty]
    private string _orderCode = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private bool _isBusy;

    public Guid? EditingOrderId { get; private set; }

    public bool CanEdit => !IsReadOnly;
    public string FormTitle => IsReadOnly ? "Detalhes do Pedido" : IsEditMode ? "Editar Pedido" : "Adicionar Novo Pedido";
    public string SubmitButtonText => IsEditMode ? "Editar" : "Adicionar";
    public string SecondaryButtonText => IsEditMode ? "Excluir" : "Limpar";
    public string TotalText => $"Total: {MoneyText.Format(SelectedDishes.Sum(d => d.Price))}";

    public bool HasUnsavedData =>
        !string.IsNullOrWhiteSpace(TableNumber) ||
        !string.IsNullOrWhiteSpace(Details) ||
        SelectedDishes.Count > 0;

    public ManageOrderViewModel(
        IOrdersService ordersService,
        IDishesService dishesService,
        IUsersService usersService,
        IUserSession session)
    {
        _ordersService = ordersService;
        _dishesService = dishesService;
        _usersService = usersService;
        _session = session;
        SelectedDishes.CollectionChanged += OnSelectedDishesChanged;
    }

    private void OnSelectedDishesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => OnPropertyChanged(nameof(TotalText));

    /// <summary>
    /// Guarda o pedido a editar (ou só visualizar, com <paramref name="readOnly"/>);
    /// é aplicado em <see cref="LoadAsync"/>, depois das listas.
    /// </summary>
    public void PrepareEdit(Orders order, bool readOnly = false)
    {
        _pendingEdit = order;
        EditingOrderId = order.Id;
        OrderCode = OrderHomeViewModel.Code(order.Id);
        IsEditMode = true;
        IsReadOnly = readOnly;
    }

    /// <summary>Carrega o cardápio e os garçons e, se houver, os dados do pedido em edição.</summary>
    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var dishes = await _dishesService.GetDishes(_session.RestaurantId);
            if (!dishes.isValid)
            {
                Failed?.Invoke(dishes.message);
                return;
            }
            _menuDishes = (dishes.data ?? [])
                .Select(d => new DishOption(d.Id, d.Name ?? string.Empty, d.Price, d.IsAvailable))
                .ToList();

            var users = await _usersService.GetUsersByRestaurant(_session.RestaurantId);
            if (!users.isValid)
            {
                Failed?.Invoke(users.message);
                return;
            }
            Waiters.Clear();
            foreach (var user in users.data ?? [])
                Waiters.Add(user);

            if (_pendingEdit is not null)
                ApplyEdit(_pendingEdit);
            else
                SelectedWaiter = Waiters.FirstOrDefault(w => w.Id == _session.CurrentUser?.Id) ?? Waiters.FirstOrDefault();

            RefreshAvailableDishes();
            ResetErrorDisplay();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyEdit(Orders order)
    {
        TableNumber = order.TableNumber;
        SelectedWaiter = Waiters.FirstOrDefault(w => w.Id == order.UserId);
        Details = order.Details;
        StatusText = $"{OrderCode} · Status atual: {OrderStatusStyle.Label(order.Status)}";

        SelectedDishes.Clear();
        foreach (var dish in order.Dishes ?? [])
            SelectedDishes.Add(_menuDishes.FirstOrDefault(d => d.Id == dish.Id)
                               ?? new DishOption(dish.Id, dish.Name ?? string.Empty, dish.Price, dish.IsAvailable));
    }

    #region Pratos

    public bool TryAddDish(string? dishName)
    {
        if (string.IsNullOrWhiteSpace(dishName))
            return false;

        var dish = _menuDishes.FirstOrDefault(d =>
            d.IsAvailable && string.Equals(d.Name, dishName.Trim(), StringComparison.CurrentCultureIgnoreCase));
        if (dish is null || SelectedDishes.Any(d => d.Id == dish.Id))
            return false;

        SelectedDishes.Add(dish);
        DishName = string.Empty;
        RefreshAvailableDishes();
        return true;
    }

    public void RemoveDish(DishOption dish)
    {
        SelectedDishes.Remove(dish);
        RefreshAvailableDishes();
    }

    private void RefreshAvailableDishes()
    {
        AvailableDishNames.Clear();
        foreach (var dish in _menuDishes.Where(d => d.IsAvailable && SelectedDishes.All(s => s.Id != d.Id)))
            AvailableDishNames.Add(dish.Name);
    }

    public static ValidationResult? ValidateDishName(string? dishName, ValidationContext context)
    {
        if (string.IsNullOrEmpty(dishName))
            return ValidationResult.Success;

        var vm = (ManageOrderViewModel)context.ObjectInstance;
        return vm._menuDishes.Any(d => d.IsAvailable && d.Name.Contains(dishName, StringComparison.CurrentCultureIgnoreCase))
            ? new ValidationResult("O Prato especificado não foi adicionado. Pressione 'Enter'")
            : new ValidationResult("Prato digitado não se encontra no cardápio!");
    }

    #endregion

    public static ValidationResult? ValidateTableNumber(string? table, ValidationContext context)
        => int.TryParse(table, out var number) && number is >= 1 and <= 999
            ? ValidationResult.Success
            : new ValidationResult("Informe uma mesa de 1 a 999");

    private bool CanSave() => !IsBusy;

    /// <summary>Valida e salva o pedido. O prato digitado e não confirmado não impede salvar: só gera aviso.</summary>
    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        if (IsReadOnly)
            return;

        ValidateAllAndShowErrors();
        var blocking = GetErrors().Any(e => !e.MemberNames.Contains(nameof(DishName)));
        if (blocking)
        {
            Failed?.Invoke("Existem campos inválidos ou não preenchidos. Verifique os campos destacados.");
            return;
        }
        if (SelectedDishes.Count == 0)
        {
            Failed?.Invoke("Lista de pratos pedidos está vazia! Digite o prato e pressione 'Enter'.");
            return;
        }

        IsBusy = true;
        try
        {
            var dto = new OrderDto(
                TableNumber: TableNumber!.Trim(),
                WaiterId: SelectedWaiter!.Id,
                DishIds: SelectedDishes.Select(d => d.Id).ToList(),
                Details: Details,
                RestaurantId: _session.RestaurantId);

            if (EditingOrderId is { } id)
            {
                var response = await _ordersService.UpdateOrder(id, dto);
                if (!response.isValid) { Failed?.Invoke(response.message); return; }
                Saved?.Invoke($"O pedido {OrderHomeViewModel.Code(id)} foi atualizado com sucesso!");
            }
            else
            {
                var response = await _ordersService.AddOrder(dto);
                if (!response.isValid || response.data is null) { Failed?.Invoke(response.message); return; }
                Saved?.Invoke($"Pedido {OrderHomeViewModel.Code(response.data.Id)} foi adicionado!");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Exclui o pedido em edição (a confirmação é feita pela tela).</summary>
    public async Task<ResponseData<string>> DeleteAsync()
    {
        if (EditingOrderId is not { } id || IsReadOnly)
            return ResponseData<string>.Fail("Nenhum pedido em edição.");

        IsBusy = true;
        try
        {
            var response = await _ordersService.DeleteOrder(id, _session.RestaurantId);
            if (response.isValid)
                Deleted?.Invoke($"O pedido {OrderHomeViewModel.Code(id)} foi excluído.");
            return response;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void Clear()
    {
        TableNumber = null;
        Details = null;
        DishName = null;
        SelectedDishes.Clear();
        SelectedWaiter = Waiters.FirstOrDefault(w => w.Id == _session.CurrentUser?.Id) ?? Waiters.FirstOrDefault();
        RefreshAvailableDishes();
        ResetErrorDisplay();
    }
}

/// <summary>Prato do cardápio selecionável em um pedido.</summary>
public record DishOption(Guid Id, string Name, decimal Price, bool IsAvailable);
