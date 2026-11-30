using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Rango.Business.Models;
using Rango.App.Views;

namespace Rango.App.Controls;

public partial class FoodDashboardCards : UserControl
{
    public static readonly StyledProperty<Dishes> CurrentFoodProperty =
        AvaloniaProperty.Register<FoodDashboardCards, Dishes>(nameof(CurrentFood));
    public Dishes CurrentFood
    {
        get => GetValue(CurrentFoodProperty);
        set => SetValue(CurrentFoodProperty, value);
    }
    public FoodDashboardCards()
    {
        InitializeComponent();
        // TODO: Ao mudar CurrentFood, preencher nome, lista de ingredientes (via DishProducts) e foto do prato
        //       (fallback: avares://Rango.App/Assets/DefaultFoodDashboard_bg.jpg).
    }

    private void FoodCardEditButton_OnClick(object sender, RoutedEventArgs e)
    {
        // TODO: Abrir ManageFoodView(CurrentFood.Id) em "MODO VISUALIZAÇÃO" (todos os campos e botões desabilitados).
    }
}