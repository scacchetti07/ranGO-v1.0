using Rango.Business.Enums;
using Rango.Business.Helpers;
using Rango.Business.Interfaces.Services;

namespace Rango.Business.Services;

public class DataChangeNotifier : IDataChangeNotifier
{
    public event EventHandler<DataArea>? Changed;

    /// <summary>Notifica os ouvintes; a falha de um ouvinte vai para o log e não desfaz a gravação já concluída.</summary>
    public void Notify(DataArea area)
    {
        try
        {
            Changed?.Invoke(this, area);
        }
        catch (Exception ex)
        {
            ServiceErrors.Friendly(ex, string.Empty);
        }
    }
}
