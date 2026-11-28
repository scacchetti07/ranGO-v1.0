using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Rango.App.Controllers;
using Rango.Business.Models;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using Rango.App.Controllers;
using Rango.Business.Enums;

namespace Rango.App.Views;

public partial class ManageFoodView : Window
{
    public List<Products> AutoCompleteSelectedProducts { get; } = [];
    private Guid? _editFoodId;
    private string FoodImagePath { get; set; }
    private string _originalFoodpath;
    private const string ImagePath = @"C:\ranGO\GaleriaDosPratos";

    public delegate void FoodMenuAddedDelegate(Dishes? foods);

    public event FoodMenuAddedDelegate FoodMenuAdded;
    
    private TaskCompletionSource<Dishes> _task = new();

    public ManageFoodView()
    {
        InitializeComponent();
        Directory.CreateDirectory(ImagePath);
        ProductsAutoCompleteBox.AddHandler(KeyDownEvent, (sender, e) =>
        {
            if (sender is not AutoCompleteBox autoComplete)
                return;
            if (e.Key != Key.Tab || autoComplete.Text is null || autoComplete.Text.Trim() == "")
                return;

            string item = autoComplete.ItemsSource!
                .Cast<string>()
                .FirstOrDefault(item =>
                    autoComplete.TextFilter?.Invoke(autoComplete.Text, item) ?? true);
            if (item is null)
                return;

            autoComplete.Text = item;
            autoComplete.CaretIndex = autoComplete.Text.Length;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);

       // ProductsAutoCompleteBox.ItemsSource = Database.ProductsList.Select(p => p.Name);
        ProductsAutoCompleteBox.ItemsSource = new List<string>(); // TODO(remap): Database não existe mais
    }
    public ManageFoodView(Guid id) : this()
    {
        _editFoodId = id;
        _ = EditFoodAsync(id);
    }

    private async Task EditFoodAsync(Guid id)
    {
        // TODO(remap): Id agora é Guid; FindFoodMenu recebe string
        //var selectedFood = await FoodMenuController.FindFoodMenu(id);
        var selectedFood = await FoodMenuController.FindFoodMenu(id.ToString());

        if (selectedFood is null)
        {
            Dispatcher.UIThread.Post(async () =>
            {
                var checkMsgBox = MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
                {
                    ContentHeader = "Determinado prato não existe no contexto atual",
                    ContentMessage = "O prato que você escolheu não existe no cardápio.",
                    ButtonDefinitions = ButtonEnum.Ok,
                    Icon = MsBox.Avalonia.Enums.Icon.Info,
                    CanResize = false,
                    ShowInCenter = true,
                    SizeToContent = SizeToContent.WidthAndHeight,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                   SystemDecorations = SystemDecorations.BorderOnly
                });
                await checkMsgBox.ShowAsync();
            }, DispatcherPriority.Background);
            return;
        }
        // Conteúdo
        AddButton.Content = "Editar";
        // TODO(remap): FoodName/FoodDescription/FoodPrice/FoodPhotoPath -> Name/Description/Price/PhotoUrl
        //NameTextBox.Text = selectedFood.FoodName;
        //DescriptionTextBox.Text = selectedFood.FoodDescription;
        //PriceTextBox.Text = selectedFood.FoodPrice.ToString("f2").PadLeft(6, '_');
        NameTextBox.Text = selectedFood.Name;
        DescriptionTextBox.Text = selectedFood.Description;
        PriceTextBox.Text = selectedFood.Price.ToString("f2").PadLeft(6, '_');
        
        // Salvando Imagem nas variaveis
        //_originalFoodpath = selectedFood.FoodPhotoPath;
        _originalFoodpath = selectedFood.PhotoUrl;
        FoodImagePath = Path.Combine(ImagePath, Guid.NewGuid() + Path.GetExtension(_originalFoodpath));
        
        // Determinando estilo
        ButtonTitle.IsVisible = false;
        //ButtonContent.Content = $"Fonte: {selectedFood.FoodPhotoPath} \n\nClique novamente para alterar a foto caso deseje.";
        ButtonContent.Content = $"Fonte: {selectedFood.PhotoUrl} \n\nClique novamente para alterar a foto caso deseje.";
        
        // TODO(remap): ListOfIngredients não existe mais (agora via DishProducts)
        // Procurando produtos pelo id dos ingredientes
        //List<Products> products = selectedFood.ListOfIngredients.Select(id => ProductsController.FindProduct(id)).ToList();
        //
        //foreach (var prod in products)
        //{
        //    AutoCompleteSelectedProducts.Add(prod);
        //    TagContentStackPanel.Children.Add(GenereteAutoCompleteTag(prod));
        //
        //    var itemSource = ProductsAutoCompleteBox.ItemsSource.Cast<string>().ToList();
        //    itemSource.Remove(prod.Name);
        //    ProductsAutoCompleteBox.ItemsSource = itemSource;
        //}
    }
    private List<string> GetTextBox()
    {
        return new()
        {
            NameTextBox.Text,
            DescriptionTextBox.Text,
            PriceTextBox.Text,
        };
    }

    public async Task<Dishes> GetFood() => await _task.Task;
    private void ProductsAutoCompleteBox_OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;

        Products prod = ProductsController.FindProductByNameAsync(ProductsAutoCompleteBox.Text);
        if (prod is null || AutoCompleteSelectedProducts.Any(p => p.Id == prod.Id)) return;

        AutoCompleteSelectedProducts.Add(prod);
        var itemSource = ProductsAutoCompleteBox.ItemsSource.Cast<string>().ToList();
        itemSource.Remove(prod.Name);
        ProductsAutoCompleteBox.ItemsSource = itemSource;

        ProductsAutoCompleteBox.Text = "";
        TagContentStackPanel.Children.Add(GenereteAutoCompleteTag(prod));
    }

    public Border GenereteAutoCompleteTag(Products product)
    {
        Label label = new() { Content = product.Name };
        Image image = new();
        StackPanel stackPanel = new() { Children = { label, image } };

        var border = new Border
        {
            Child = stackPanel,
            Classes = { "AutoCompleteTag" }
        };
        border.PointerPressed += (_, _) =>
        {
            AutoCompleteSelectedProducts.Remove(product);
            TagContentStackPanel.Children.Remove(border);

            var itemSource = ProductsAutoCompleteBox.ItemsSource.Cast<string>().ToList();
            itemSource.Add(product.Name);
            ProductsAutoCompleteBox.ItemsSource = itemSource;
        };
        return border;
    }

    private void ClearTextBoxButton_OnClick(object sender, RoutedEventArgs e)
    {
        NameTextBox.Text = "";
        DescriptionTextBox.Text = "";
        PriceTextBox.Text = null;
        CategoryComboBox.SelectedIndex = 0;
        ButtonTitle.IsVisible = true;
        ButtonContent.Content = "Arquivos em .png e .jpg";

        AutoCompleteSelectedProducts.Clear();
        TagContentStackPanel.Children.Clear();
       // ProductsAutoCompleteBox.ItemsSource = Database.ProductsList.Select(p => p.Name);
        ProductsAutoCompleteBox.ItemsSource = new List<string>(); // TODO(remap): Database não existe mais
    }

    private async void AddButton_OnClick(object sender, RoutedEventArgs e)
    {
        double foodPrice = Convert.ToDouble(PriceTextBox.Text.Replace("_", ""));
        List<string> textBoxes = GetTextBox();
        if (textBoxes.Any(string.IsNullOrEmpty)) return;
        if (!AutoCompleteSelectedProducts.Any()) return;

        GetFoodType(((CategoryComboBox.SelectedItem as ComboBoxItem)!).Content!.ToString(),
            out FoodTypesEnum? foodType);
        
        File.Copy(_originalFoodpath, FoodImagePath);
        //Dishes newFood = new(NameTextBox.Text, AutoCompleteSelectedProducts.Select(p => p.Id).ToList(), foodPrice,
        //    foodType, DescriptionTextBox.Text, FoodImagePath);
        var newFood = new Dishes();
        
        if (_editFoodId is not null)
        {
            newFood.Id = _editFoodId.Value;
            Close();
            return;
        }
        
        FoodMenuAdded?.Invoke(newFood);
        _task.TrySetResult(newFood);
        Dispatcher.UIThread.Post(() =>
        {
            Close();
            AutoCompleteSelectedProducts.Clear();
            TagContentStackPanel.Children.Clear(); 
        },DispatcherPriority.Background);
        
    }

    private async void AddImageProduct_OnClick(object sender, RoutedEventArgs e)
    {
        FilePickerOpenOptions fileoption = new()
        {
            AllowMultiple = false,
            Title = "Selecione a foto do produto",
            FileTypeFilter = new List<FilePickerFileType>
            {
                FilePickerFileTypes.ImageJpg, FilePickerFileTypes.ImagePng
            }
        };
        var result = (await GetTopLevel(this)!.StorageProvider.OpenFilePickerAsync(fileoption).ConfigureAwait(false)).FirstOrDefault();
        if (result is null) return;

        _originalFoodpath = result.Path.LocalPath;
        FoodImagePath = Path.Combine(ImagePath, Guid.NewGuid() + Path.GetExtension(_originalFoodpath));
        Dispatcher.UIThread.Post(() =>
        {
            ButtonTitle.IsVisible = false;
            ButtonContent.Content = $"Fonte: {_originalFoodpath} \nClique novamente para alterar a foto caso deseje.";
        },DispatcherPriority.Background);
        
    }

    private void ReturnButton_OnClick(object sender, RoutedEventArgs e)
    {
        List<string> textBoxes = GetTextBox();
        if (textBoxes.TrueForAll(txt => string.IsNullOrEmpty(txt)) && AutoCompleteSelectedProducts.Count == 0)
        {
            Close();
            return;
        }

        Dispatcher.UIThread.Post(async () =>
        {
            var checkMsgBox = MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
            {
                ContentHeader = "Dados ainda digitados.",
                ContentMessage =
                    "Ainda existem dados escritos nos campos de cadastro,\nQuer realmente sair do cadastro?",
                ButtonDefinitions = ButtonEnum.YesNo,
                Icon = MsBox.Avalonia.Enums.Icon.Info,
                CanResize = false,
                ShowInCenter = true,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
              SystemDecorations = SystemDecorations.BorderOnly
            });
            var result = await checkMsgBox.ShowAsync();
            if (result == ButtonResult.Yes) Close();
        }, DispatcherPriority.Background);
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