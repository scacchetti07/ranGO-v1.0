using Avalonia.Media;
using Rango.Business.Enums;

namespace Rango.App.Helpers;

/// <summary>Textos e cores de cada status do pedido (tag do card e botão de avançar status).</summary>
internal static class OrderStatusStyle
{
    public static string Label(OrderStatusEnum status) => status switch
    {
        OrderStatusEnum.NEW => "Novo",
        OrderStatusEnum.PREPARING => "Preparando",
        OrderStatusEnum.IN_ATTENDEMENT => "Em atendimento",
        _ => "Fechado"
    };

    /// <summary>(fundo, borda, texto) da tag de status — mesmas cores da primeira versão.</summary>
    public static (IBrush background, IBrush border, IBrush foreground) TagColors(OrderStatusEnum status) => status switch
    {
        OrderStatusEnum.NEW => (Brush.Parse("#59D87249"), Brush.Parse("#D87249"), Brush.Parse("#351C12")),
        OrderStatusEnum.PREPARING => (Brush.Parse("#59DCB861"), Brush.Parse("#DCB861"), Brush.Parse("#3C3119")),
        OrderStatusEnum.IN_ATTENDEMENT => (Brush.Parse("#593374B9"), Brush.Parse("#3374B9"), Brush.Parse("#10233A")),
        _ => (Brush.Parse("#596EA759"), Brush.Parse("#6EA759"), Brush.Parse("#203817"))
    };

    /// <summary>Botão de avançar: cor, ícone e dica da próxima etapa. Null quando o pedido está fechado.</summary>
    public static (IBrush background, string icon, string tooltip)? NextAction(OrderStatusEnum status) => status switch
    {
        OrderStatusEnum.NEW => (Brush.Parse("#D87249"), "/Assets/Icons/SVG/IconCooking.svg", "Iniciar preparo"),
        OrderStatusEnum.PREPARING => (Brush.Parse("#DCB861"), "/Assets/Icons/SVG/IconMenu.svg", "Levar à mesa (em atendimento)"),
        OrderStatusEnum.IN_ATTENDEMENT => (Brush.Parse("#6EA759"), "/Assets/Icons/SVG/IconCheck.svg", "Fechar pedido"),
        _ => null
    };
}
