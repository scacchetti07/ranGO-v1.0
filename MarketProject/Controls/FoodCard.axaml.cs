using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Rango.App.Helpers;
using Rango.App.Services;
using Rango.Business.Helpers;
using Rango.Business.Models;

namespace Rango.App.Controls;

/// <summary>Card de prato do cardápio. Editar/Excluir sobem como eventos roteados para a tela tratar.</summary>
public partial class FoodCard : UserControl
{
    public static readonly StyledProperty<Dishes?> DishProperty =
        AvaloniaProperty.Register<FoodCard, Dishes?>(nameof(Dish));

    public static readonly RoutedEvent<DishRequestEventArgs> EditRequestedEvent =
        RoutedEvent.Register<FoodCard, DishRequestEventArgs>(nameof(EditRequested), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<DishRequestEventArgs> DeleteRequestedEvent =
        RoutedEvent.Register<FoodCard, DishRequestEventArgs>(nameof(DeleteRequested), RoutingStrategies.Bubble);

    public Dishes? Dish
    {
        get => GetValue(DishProperty);
        set => SetValue(DishProperty, value);
    }

    public event System.EventHandler<DishRequestEventArgs> EditRequested
    {
        add => AddHandler(EditRequestedEvent, value);
        remove => RemoveHandler(EditRequestedEvent, value);
    }

    public event System.EventHandler<DishRequestEventArgs> DeleteRequested
    {
        add => AddHandler(DeleteRequestedEvent, value);
        remove => RemoveHandler(DeleteRequestedEvent, value);
    }

    public FoodCard()
    {
        InitializeComponent();
        DishProperty.Changed.AddClassHandler<FoodCard>((card, _) => card.UpdateFoodCard());
    }

    /// <summary>
    /// Preenche o card. Prato indisponível continua no cardápio (pode ser editado), mas aparece esmaecido
    /// e não entra em pedidos novos. A foto é carregada por último e descartada se o card já recebeu outro prato.
    /// </summary>
    private async void UpdateFoodCard()
    {
        var dish = Dish;
        if (dish is null) return;

        FoodNameLabel.Content = dish.Name;
        FoodPriceTextBlock.Text = MoneyText.Format(dish.Price);
        FoodCodeTextBlock.Text = DisplayCode.For(DisplayCode.Menu, dish.Id);

        var ingredients = (dish.Ingredients ?? [])
            .Where(i => i.Product is { IsDeleted: false })
            .Select(i => i.Product!.Name ?? string.Empty)
            .ToList();
        FoodIngredientsTextBlock.Text = ingredients.Count switch
        {
            0 => "Sem ingredientes",
            1 => ingredients[0],
            _ => $"{ingredients[0]} + {ingredients.Count - 1}"
        };

        Opacity = dish.IsAvailable ? 1 : 0.55;
        ToolTip.SetTip(this, dish.IsAvailable ? null : "Indisponível: não aparece para novos pedidos");

        var bitmap = await DishPhotoLoader.LoadAsync(dish.PhotoUrl, 200);
        if (!ReferenceEquals(dish, Dish)) return;
        FoodPictureImageBrush.Background = new ImageBrush(bitmap) { Stretch = Stretch.UniformToFill };
    }

    private void EditFoodButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (Dish is not null)
            RaiseEvent(new DishRequestEventArgs(EditRequestedEvent, Dish));
    }

    private void DeleteFoodButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (Dish is not null)
            RaiseEvent(new DishRequestEventArgs(DeleteRequestedEvent, Dish));
    }
}

public class DishRequestEventArgs : RoutedEventArgs
{
    public Dishes Dish { get; }

    public DishRequestEventArgs(RoutedEvent routedEvent, Dishes dish) : base(routedEvent)
    {
        Dish = dish;
    }
}
