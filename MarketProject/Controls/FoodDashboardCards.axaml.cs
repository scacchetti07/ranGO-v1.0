using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Rango.App.Services;
using Rango.Business.Models;

namespace Rango.App.Controls;

/// <summary>Card de prato recém-adicionado no Dashboard. O clique sobe como evento para abrir a visualização.</summary>
public partial class FoodDashboardCards : UserControl
{
    public static readonly StyledProperty<Dishes?> CurrentFoodProperty =
        AvaloniaProperty.Register<FoodDashboardCards, Dishes?>(nameof(CurrentFood));

    public static readonly RoutedEvent<DishRequestEventArgs> ViewRequestedEvent =
        RoutedEvent.Register<FoodDashboardCards, DishRequestEventArgs>(nameof(ViewRequested), RoutingStrategies.Bubble);

    public Dishes? CurrentFood
    {
        get => GetValue(CurrentFoodProperty);
        set => SetValue(CurrentFoodProperty, value);
    }

    public event System.EventHandler<DishRequestEventArgs> ViewRequested
    {
        add => AddHandler(ViewRequestedEvent, value);
        remove => RemoveHandler(ViewRequestedEvent, value);
    }

    public FoodDashboardCards()
    {
        InitializeComponent();
        CurrentFoodProperty.Changed.AddClassHandler<FoodDashboardCards>((card, _) => card.UpdateFoodCard());
    }

    private async void UpdateFoodCard()
    {
        var dish = CurrentFood;
        if (dish is null) return;

        FoodNameTextBlock.Text = dish.Name;
        var ingredients = (dish.Ingredients ?? [])
            .Where(i => i.Product is { IsDeleted: false })
            .Select(i => i.Product!.Name)
            .ToList();
        IngredientsListTextBlock.Text = ingredients.Count > 0 ? string.Join(", ", ingredients) : "Sem ingredientes cadastrados.";

        var bitmap = await DishPhotoLoader.LoadAsync(dish.PhotoUrl, 400, dashboard: true);
        if (!ReferenceEquals(dish, CurrentFood)) return;
        FoodImageBorder.Background = new ImageBrush(bitmap) { Stretch = Stretch.UniformToFill };
    }

    private void FoodCardEditButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (CurrentFood is not null)
            RaiseEvent(new DishRequestEventArgs(ViewRequestedEvent, CurrentFood));
    }
}
