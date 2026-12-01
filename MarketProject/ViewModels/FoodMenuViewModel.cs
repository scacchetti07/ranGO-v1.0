using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Rango.App.Services;
using Rango.Business.DTOs;
using Rango.Business.Helpers;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

/// <summary>Painel do cardápio (aberto pela tela de pedidos): lista, filtro por categoria e busca.</summary>
public partial class FoodMenuViewModel : ViewModelBase
{
    public const string AllCategories = "Todos";

    private const string DefaultEmptyDescription = "Clique em \"Adicionar Novo Prato\" para montar o cardápio.";

    private readonly IDishesService _dishesService;
    private readonly IUserSession _session;
    private List<Dishes> _dishes = [];
    private List<Categories> _categories = [];

    /// <summary>Pratos exibidos (já filtrados).</summary>
    public ObservableCollection<Dishes> Items { get; } = [];

    /// <summary>"Todos" + nomes das categorias, na ordem do ComboBox.</summary>
    public ObservableCollection<string> CategoryFilters { get; } = [AllCategories];

    [ObservableProperty]
    private int _selectedCategoryIndex;

    [ObservableProperty]
    private string? _searchText;

    /// <summary>Cardápio sem nenhum prato: mostra o estado vazio.</summary>
    [ObservableProperty]
    private bool _isEmpty;

    /// <summary>Há pratos, mas nenhum corresponde ao filtro/busca.</summary>
    [ObservableProperty]
    private bool _hasNoResults;

    [ObservableProperty]
    private string _emptyDescription = DefaultEmptyDescription;

    public FoodMenuViewModel(IDishesService dishesService, IUserSession session)
    {
        _dishesService = dishesService;
        _session = session;
    }

    partial void OnSelectedCategoryIndexChanged(int value) => RefreshItems();

    partial void OnSearchTextChanged(string? value) => RefreshItems();

    public async Task LoadAsync()
    {
        if (_categories.Count == 0)
        {
            var categories = await _dishesService.GetCategories();
            if (categories.isValid)
            {
                _categories = categories.data ?? [];
                var selected = SelectedCategoryIndex;
                CategoryFilters.Clear();
                CategoryFilters.Add(AllCategories);
                foreach (var category in _categories)
                    CategoryFilters.Add(category.Name ?? string.Empty);
                SelectedCategoryIndex = selected < CategoryFilters.Count ? selected : 0;
            }
        }

        var response = await _dishesService.GetDishes(_session.RestaurantId);
        _dishes = response.isValid ? response.data ?? [] : [];
        EmptyDescription = response.isValid
            ? DefaultEmptyDescription
            : "Não foi possível carregar o cardápio agora. Tente novamente em instantes.";
        RefreshItems();
    }

    public Task<ResponseData<string>> DeleteAsync(Dishes dish)
        => _dishesService.DeleteDish(dish.Id, _session.RestaurantId);

    /// <summary>
    /// Aplica categoria e busca ("MN-..." procura pelo código, senão pelo nome) e ordena com os
    /// disponíveis primeiro, depois por nome.
    /// </summary>
    private void RefreshItems()
    {
        IEnumerable<Dishes> filtered = _dishes;

        if (SelectedCategoryIndex > 0 && SelectedCategoryIndex < CategoryFilters.Count)
        {
            var category = CategoryFilters[SelectedCategoryIndex];
            filtered = filtered.Where(d => string.Equals(d.Category?.Name, category, StringComparison.OrdinalIgnoreCase));
        }

        var search = SearchText?.Trim();
        if (!string.IsNullOrEmpty(search))
            filtered = DisplayCode.LooksLikeCode(DisplayCode.Menu, search)
                ? filtered.Where(d => DisplayCode.Matches(DisplayCode.Menu, d.Id, search))
                : filtered.Where(d => (d.Name ?? string.Empty).Contains(search, StringComparison.CurrentCultureIgnoreCase));

        Items.Clear();
        foreach (var dish in filtered.OrderByDescending(d => d.IsAvailable).ThenBy(d => d.Name))
            Items.Add(dish);

        IsEmpty = _dishes.Count == 0;
        HasNoResults = !IsEmpty && Items.Count == 0;
    }
}
