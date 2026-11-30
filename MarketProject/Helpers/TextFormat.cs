using System.Linq;

namespace Rango.App.Helpers;

/// <summary>Formatação de documentos para exibição (no banco eles ficam só com dígitos).</summary>
internal static class TextFormat
{
    public static string OnlyDigits(string? value)
        => new((value ?? string.Empty).Where(char.IsDigit).ToArray());

    public static string Cnpj(string? value)
    {
        var d = OnlyDigits(value);
        return d.Length == 14 ? $"{d[..2]}.{d[2..5]}.{d[5..8]}/{d[8..12]}-{d[12..]}" : value ?? string.Empty;
    }

    public static string Cep(string? value)
    {
        var d = OnlyDigits(value);
        return d.Length == 8 ? $"{d[..5]}-{d[5..]}" : value ?? string.Empty;
    }

    public static string Phone(string? value)
    {
        var d = OnlyDigits(value);
        return d.Length switch
        {
            10 => $"({d[..2]}) {d[2..6]}-{d[6..]}",
            11 => $"({d[..2]}) {d[2..7]}-{d[7..]}",
            _ => value ?? string.Empty
        };
    }
}
