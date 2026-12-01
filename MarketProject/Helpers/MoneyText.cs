using System.Globalization;

namespace Rango.App.Helpers;

/// <summary>Valores em reais no formato brasileiro ("12,50" / "1.234,50").</summary>
internal static class MoneyText
{
    public static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");
    public const decimal MaxValue = 99_999_999.99m;

    public static decimal? TryParse(string? text)
        => decimal.TryParse(text, NumberStyles.Number, PtBr, out var value) ? value : null;

    /// <summary>"R$ 1.234,50"</summary>
    public static string Format(decimal value) => value.ToString("C2", PtBr);

    /// <summary>"1.234,50" (para preencher campos de texto)</summary>
    public static string FormatInput(decimal value) => value.ToString("N2", PtBr);
}
