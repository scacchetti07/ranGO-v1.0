using Avalonia;
using Avalonia.Controls;

namespace Rango.App.Controls;

/// <summary>Mensagem exibida no lugar de uma listagem vazia.</summary>
public partial class EmptyState : UserControl
{
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<EmptyState, string?>(nameof(Title));

    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<EmptyState, string?>(nameof(Description));

    public static readonly StyledProperty<string?> IconPathProperty =
        AvaloniaProperty.Register<EmptyState, string?>(nameof(IconPath));

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public string? IconPath
    {
        get => GetValue(IconPathProperty);
        set => SetValue(IconPathProperty, value);
    }

    public EmptyState()
    {
        InitializeComponent();
    }
}
