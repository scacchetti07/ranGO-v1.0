using System.ComponentModel.DataAnnotations;
using Avalonia;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Rango.App.ViewModels;

public partial class RegisterMinMaxViewModel : ViewModelBase
{
    private const string MaxBelowMinMessage = "Estoque máximo é inferior ao mínimo";

    [ObservableProperty]
    private ISolidColorBrush? _changeBackground;

    public RegisterMinMaxViewModel()
    {
        ChangeBackground = GetBackgroundByTheme(Application.Current?.RequestedThemeVariant?.ToString());
    }

    private static ISolidColorBrush? GetBackgroundByTheme(string? theme) => theme switch
    {
        "Light" => new SolidColorBrush(Color.Parse("#D6DBE2")),
        "Dark" => new SolidColorBrush(Color.Parse("#1C1F2B")),
        _ => null
    };

    [ObservableProperty]
    private string _sectionTitle = "Em dias úteis";

    // Dias de semana
    [ObservableProperty]
    private int _weekdaysMin;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(RegisterMinMaxViewModel), nameof(ValidateWeekdaysMax))]
    private int _weekdaysMax;

    partial void OnWeekdaysMinChanged(int value) => ValidateProperty(WeekdaysMax, nameof(WeekdaysMax));

    public static ValidationResult? ValidateWeekdaysMax(int max, ValidationContext context)
        => CheckRange(((RegisterMinMaxViewModel)context.ObjectInstance).WeekdaysMin, max);

    // Fins de semana
    [ObservableProperty]
    private int _weekendsMin;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(RegisterMinMaxViewModel), nameof(ValidateWeekendsMax))]
    private int _weekendsMax;

    partial void OnWeekendsMinChanged(int value) => ValidateProperty(WeekendsMax, nameof(WeekendsMax));

    public static ValidationResult? ValidateWeekendsMax(int max, ValidationContext context)
        => CheckRange(((RegisterMinMaxViewModel)context.ObjectInstance).WeekendsMin, max);

    // Eventos
    [ObservableProperty]
    private int _eventsMin;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(RegisterMinMaxViewModel), nameof(ValidateEventsMax))]
    private int _eventsMax;

    partial void OnEventsMinChanged(int value) => ValidateProperty(EventsMax, nameof(EventsMax));

    public static ValidationResult? ValidateEventsMax(int max, ValidationContext context)
        => CheckRange(((RegisterMinMaxViewModel)context.ObjectInstance).EventsMin, max);

    private static ValidationResult? CheckRange(int min, int max)
        => max < min ? new ValidationResult(MaxBelowMinMessage) : ValidationResult.Success;
}