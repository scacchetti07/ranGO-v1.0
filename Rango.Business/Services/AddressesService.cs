using Rango.Business.Settings;
using Rango.Business.Helpers;
using System.Net.Http.Json;
using System.Text.Json;
using Rango.Business.DTOs;
using Rango.Business.DTOs.Adresses;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;

namespace Rango.Business.Services;

public class AddressesService : IAddressesServices
{
    private readonly IAddressesRepository _addressesRepository;
    private readonly HttpClient _http;

    public AddressesService(IAddressesRepository addressesRepository, HttpClient http)
    {
        _addressesRepository = addressesRepository;
        _http = http;
    }

    public async Task<ResponseData<ViaCepDto>> GetByViaCepAsync(string cep, CancellationToken ct = default)
    {
        try
        {
            var digits = new string(cep.Where(char.IsDigit).ToArray());
            if (digits.Length != 8) return ResponseData<ViaCepDto>.Fail("CEP mal formatado");

            using var json = await _http.GetFromJsonAsync<JsonDocument>($"{digits}/json/", ct);
            if (json is null || json.RootElement.TryGetProperty("erro", out _))
                return ResponseData<ViaCepDto>.Fail("CEP não encontrado");

            return ResponseData<ViaCepDto>.Success("CEP encontrado!", json.RootElement.Deserialize<ViaCepDto>());
        }
        catch (Exception)
        {
            return ResponseData<ViaCepDto>.Fail("Erro na busca de CEP");
        }
    }

    public async Task<ResponseData<FullAddressDto>> GetAddressesByCepAsync(string cep)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var digits = new string(cep.Where(char.IsDigit).ToArray());
            var address = await _addressesRepository.GetByCep(digits);

            return address is null
                ? ResponseData<FullAddressDto>.Fail("Endereço não encontrado.")
                : ResponseData<FullAddressDto>.Success("Endereço encontrado!", FullAddressDto.FromModel(address));
        }
        catch (Exception ex)
        {
            return ResponseData<FullAddressDto>.Fail(ServiceErrors.Friendly(ex, "Não foi possível buscar o endereço."));
        }
    }

    public async Task<ResponseData<FullAddressDto>> GetAddressesById(Guid id)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var address = await _addressesRepository.GetByIdAsync(id);

            return address is null
                ? ResponseData<FullAddressDto>.Fail("Endereço não encontrado.")
                : ResponseData<FullAddressDto>.Success("Endereço encontrado!", FullAddressDto.FromModel(address));
        }
        catch (Exception ex)
        {
            return ResponseData<FullAddressDto>.Fail(ServiceErrors.Friendly(ex, "Não foi possível buscar o endereço."));
        }
    }
}
