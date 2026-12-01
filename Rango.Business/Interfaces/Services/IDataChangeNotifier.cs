using Rango.Business.Enums;

namespace Rango.Business.Interfaces.Services;

/// <summary>
/// Aviso central de alterações: os serviços notificam depois de gravar com sucesso, e as telas que resumem
/// dados de várias áreas (como o Dashboard) se atualizam sem precisar ser reabertas.
/// </summary>
public interface IDataChangeNotifier
{
    /// <summary>Disparado depois que uma área teve dados incluídos, alterados ou excluídos.</summary>
    event EventHandler<DataArea>? Changed;

    /// <summary>Informa que a área foi alterada.</summary>
    void Notify(DataArea area);
}
