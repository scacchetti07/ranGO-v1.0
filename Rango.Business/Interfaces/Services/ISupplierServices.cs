using Rango.Business.DTOs;
using Rango.Business.DTOs.Suppliers;
using Rango.Business.Models;

namespace Rango.Business.Interfaces.Services;

public interface ISupplierServices
{
    Task<ResponseData<CnpjInfoDto>> ConsultaCNPJ(string cnpj);
    Task<ResponseData<string>> Add(SuppliersDto dto);
    Task<ResponseData<string>> Update(Guid supplierId, SuppliersDto dto);
    Task<ResponseData<string>> Delete(Guid supplierId);
    Task<ResponseData<List<Suppliers>>> FindAll(Guid restaurantId);
    Task<ResponseData<List<SupplierListDto>>> GetSuppliersToSelect(Guid restaurantId);

    /// <summary>Fornecedor com entrega em andamento. Sucesso com data nula quando não há entrega.</summary>
    Task<ResponseData<Suppliers>> GetSupplierInDelivery(Guid restaurantId);

    /// <summary>Declara a entrega do fornecedor. Só existe uma entrega em andamento por restaurante.</summary>
    Task<ResponseData<string>> DeclareDelivery(Guid supplierId, Guid restaurantId);

    /// <summary>Encerra a entrega em andamento do restaurante (fornecedor volta a ficar disponível).</summary>
    Task<ResponseData<string>> FinishDelivery(Guid restaurantId);
}
