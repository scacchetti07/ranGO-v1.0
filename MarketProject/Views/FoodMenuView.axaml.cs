using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Rango.Business.Models;
using Rango.App.ViewModels;
using Rango.Business.Enums;

namespace Rango.App.Views;

public partial class FoodMenuView : UserControl
{
    private OrderHomeViewModel _vm => DataContext as OrderHomeViewModel;

    private static readonly StyledProperty<ObservableCollection<Dishes>> FoodsProperty =
        AvaloniaProperty.Register<FoodMenuView, ObservableCollection<Dishes>>("Foods");

    public delegate void FoodAddedDelegate(Dishes? food);

    public event FoodAddedDelegate FoodAdded;

    public FoodMenuView()
    {
        InitializeComponent();
        UpdateFood();
        FoodsProperty.Changed.AddClassHandler<FoodMenuView>((_, _) => UpdateFood());
        // TODO: Recarregar os cards (UpdateFood) sempre que o cardápio for alterado.
    }

    private void UpdateFood()
    {
        FoodMenuCardsPanel.Children.Clear();
        // TODO: Buscar todos os pratos (via service de Dishes) e adicionar um FoodCard por prato em FoodMenuCardsPanel.
    }

    private void UpdateFood(FoodTypesEnum? foodtype)
    {
        if (foodtype is null) return;

        FoodMenuCardsPanel.Children.Clear();
        // TODO: Buscar os pratos filtrados pela categoria (foodtype) e adicionar um FoodCard por prato em FoodMenuCardsPanel.
    }

    private void UpdateFood(IEnumerable<Dishes> searchedList)
    {
        FoodMenuCardsPanel.Children.Clear();
        // TODO: Adicionar um FoodCard por prato de searchedList em FoodMenuCardsPanel.
    }

    private async void AddFoodButton_OnClick(object sender, RoutedEventArgs e)
    {
        ManageFoodView manageFoodView = new ManageFoodView { Title = "Cadastro de Pratos" };
        manageFoodView.ShowDialog((Window)Parent!.Parent!.Parent!.Parent!.Parent!.Parent!.Parent);
        var newFood = await manageFoodView.GetFood();
        // TODO: Persistir newFood (via service de Dishes).
        manageFoodView.FoodMenuAdded += (food) =>
        {
            if (food is null)
                FoodAdded?.Invoke(null);

            FoodAdded?.Invoke(food);
        };
    }

    private void SearchTextBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        var keyword = SearchTextBox.Text;
        if (keyword.Length < 1)
        {
            UpdateFood();
            return;
        }

        // TODO: Buscar os pratos cujo nome contém keyword.
        var searchedList = new List<Dishes>();
        UpdateFood(searchedList);
    }

    private void TopicsComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FoodMenuCardsPanel is null) return;

        if (TopicsComboBox.SelectedIndex == 0)
        {
            UpdateFood();
            return;
        }

        GetFoodType((TopicsComboBox.SelectedItem as ComboBoxItem)!.Content!.ToString(), out FoodTypesEnum? foodType);
        UpdateFood(foodType);
    }

    private void GetFoodType(string item, out FoodTypesEnum? foodType)
    {
        foodType = item switch
        {
            "Entrada" => FoodTypesEnum.Appetizer,
            "Principal" => FoodTypesEnum.Main,
            "Kids" => FoodTypesEnum.Kids,
            "Vegano" => FoodTypesEnum.Vegan,
            "Salada" => FoodTypesEnum.Salad,
            "Massa" => FoodTypesEnum.Pasta,
            "Peixes" => FoodTypesEnum.Fish,
            "Sanduíche" => FoodTypesEnum.Sandwich,
            "Carnes" => FoodTypesEnum.Meat,
            "Hambúrgueres" => FoodTypesEnum.Meat,
            "Sobremesas" => FoodTypesEnum.Desserts,
            "Bebidas" => FoodTypesEnum.Drink,
            _ => null
        };
    }
}