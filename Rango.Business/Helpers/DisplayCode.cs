namespace Rango.Business.Helpers;

/// <summary>
/// Códigos curtos exibidos na tela no lugar do UUID: prefixo da entidade + 6 últimos caracteres do Id
/// (ex.: "PD-A1B2C3"). PR = produtos, SP = fornecedores, PD = pedidos, MN = cardápio (pratos).
/// </summary>
public static class DisplayCode
{
    public const string Product = "PR";
    public const string Supplier = "SP";
    public const string Order = "PD";
    public const string Menu = "MN";

    private const int Length = 6;

    /// <summary>Código de exibição do Id com o prefixo da entidade.</summary>
    public static string For(string prefix, Guid id)
        => $"{prefix}-{id.ToString("N")[^Length..].ToUpperInvariant()}";

    /// <summary>
    /// Verifica se a busca corresponde ao código, aceitando o código completo ou parte dele,
    /// com ou sem prefixo, hífen e "#" (ex.: "PD-A1B2C3", "pda1b2", "#A1B2").
    /// </summary>
    public static bool Matches(string prefix, Guid id, string? search)
    {
        var term = Normalize(search);
        if (term.Length == 0)
            return false;

        var code = Normalize(For(prefix, id));
        return code.Contains(term, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Indica se o texto tem cara de código da entidade (começa com o prefixo ou com "#").</summary>
    public static bool LooksLikeCode(string prefix, string? search)
    {
        var text = search?.Trim() ?? string.Empty;
        return text.StartsWith('#') || text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
    }

    private static string Normalize(string? value)
        => new((value ?? string.Empty).Where(char.IsLetterOrDigit).ToArray());
}
