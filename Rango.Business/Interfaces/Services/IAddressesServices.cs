using Rango.Business.DTOs;
using Rango.Business.DTOs.Adresses;

namespace Rango.Business.Interfaces.Services;

public interface IAddressesServices
{
    Task<ResponseData<ViaCepDto>> GetByViaCepAsync(string cep, CancellationToken ct = default);
    Task<ResponseData<FullAddressDto>> GetAddressesByCepAsync(string cep);
    Task<ResponseData<FullAddressDto>> GetAddressesById(Guid id);
}
