using Avalonia.Controls;
using MsBox.Avalonia;
using MsBox.Avalonia.Base;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;

namespace Rango.App.Helpers;
internal static class RangoWarn
{

    public static IMsBox<ButtonResult> Create(string header, string message, MessageBoxFlags flag)
    {
        return MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
        {
            ContentHeader = header,
            ContentMessage = message,
            ButtonDefinitions = ButtonEnum.Ok,
            Icon = ResolveIconByFlag(flag),
            CanResize = false,
            ShowInCenter = true,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            SystemDecorations = SystemDecorations.BorderOnly
        });
    }

    public static IMsBox<ButtonResult> CreateYesNo(string header, string message)
    {
        return MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
        {
            ContentHeader = header,
            ContentMessage = message,
            ButtonDefinitions = ButtonEnum.YesNo,
            Icon = Icon.Info,
            CanResize = false,
            ShowInCenter = true,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            SystemDecorations = SystemDecorations.BorderOnly
        });
    }

    public static Icon ResolveIconByFlag(MessageBoxFlags flags) 
    {
        return flags switch
        {
            MessageBoxFlags.ERROR => Icon.Error,
            MessageBoxFlags.SUCCESS => Icon.Success,
            MessageBoxFlags.WARNING => Icon.Warning,
            _ => Icon.Info,
        };
    }

}

internal enum MessageBoxFlags
{
    ERROR,
    SUCCESS,
    WARNING,
    INFO
}
