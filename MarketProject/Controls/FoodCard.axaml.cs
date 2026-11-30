using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Rango.Business.Models;
using Rango.App.Views;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;

namespace Rango.App.Controls;

public partial class FoodCard : UserControl
{
    public static readonly StyledProperty<string> FoodNameProperty =
        AvaloniaProperty.Register<FoodCard, string>(nameof(FoodName));

    public static readonly StyledProperty<string> FoodIngredientsProperty =
        AvaloniaProperty.Register<FoodCard, string>(nameof(FoodIngredients));

    public static readonly StyledProperty<double> FoodPriceProperty =
        AvaloniaProperty.Register<FoodCard, double>(nameof(FoodPrice));

    public static readonly StyledProperty<string> FoodPicturePathProperty =
        AvaloniaProperty.Register<FoodCard, string>(nameof(FoodPicturePath));

    public string FoodName
    {
        get => GetValue(FoodNameProperty);
        set => SetValue(FoodNameProperty, value);
    }

    public string FoodIngredients
    {
        get => GetValue(FoodIngredientsProperty);
        set => SetValue(FoodIngredientsProperty, value);
    }

    public double FoodPrice
    {
        get => GetValue(FoodPriceProperty);
        set => SetValue(FoodPriceProperty, value);
    }

    public string FoodPicturePath
    {
        get => GetValue(FoodPicturePathProperty);
        set => SetValue(FoodPicturePathProperty, value);
    }

    public FoodCard()
    {
        InitializeComponent();
        FoodNameProperty.Changed.AddClassHandler<FoodCard>((_, _) => UpdateFoodCard());
        FoodIngredientsProperty.Changed.AddClassHandler<FoodCard>((_, _) => UpdateFoodCard());
        FoodPriceProperty.Changed.AddClassHandler<FoodCard>((_, _) => UpdateFoodCard());
        FoodPicturePathProperty.Changed.AddClassHandler<FoodCard>((_, _) => UpdateFoodCard());
    }

    private void UpdateFoodCard()
    {
        FoodNameLabel.Content = FoodName;
        FoodIngredientsTextBlock.Text = FoodIngredients;
        FoodPriceTextBlock.Text = FoodPrice.ToString("f2", new CultureInfo("pt-BR")).Insert(0, "R$ ");

        try
        {
            var newImageBrush = FoodPicturePath is null
                ? new ImageBrush(
                    new Bitmap(AssetLoader.Open(new Uri("avares://Rango.App/Assets/DefaultFoodBackground.jpg"))))
                : new ImageBrush(new Bitmap(FoodPicturePath));

            newImageBrush.Stretch = Stretch.UniformToFill;
            FoodPictureImageBrush.Background = newImageBrush;
        }
        catch (FileNotFoundException)
        {
            FoodPictureImageBrush.Background = new ImageBrush(
                new Bitmap(AssetLoader.Open(new Uri("avares://Rango.App/Assets/DefaultFoodBackground.jpg"))))
            {
                Stretch = Stretch.UniformToFill
            };
        }
    }

    private void EditFoodButton_OnClick(object sender, RoutedEventArgs e)
    {
        // TODO: Buscar o prato pelo nome (FoodName), abrir ManageFoodView(food.Id) como diálogo e persistir o prato editado.
    }

    private void DeleteFoodButton_OnClick(object sender, RoutedEventArgs e)
    {
        // TODO: Buscar o prato pelo nome, pedir confirmação (MessageBox Sim/Não), removê-lo dos pedidos que o contêm,
        //       excluí-lo do cardápio (via service de Dishes) e apagar o arquivo da foto (PhotoUrl).
    }
}