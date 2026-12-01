using Rango.Business.Settings;
using Rango.Business.Helpers;
using System.Net;
using Newtonsoft.Json;
using Rango.Business.DTOs;
using Rango.Business.DTOs.Adresses;
using Rango.Business.DTOs.Suppliers;
using Rango.Business.Enums;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.Business.Services;

public class SuppliersService : ISupplierServices
{
    private readonly ISuppliersRepository _suppliersRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IAddressesRepository _addressesRepository;
    private readonly IProductRepository _productRepository;
    private readonly IDataChangeNotifier _notifier;

    public SuppliersService(
        ISuppliersRepository suppliersRepository,
        IRestaurantRepository restaurantRepository,
        IAddressesRepository addressesRepository,
        IProductRepository productRepository,
        IDataChangeNotifier notifier)
    {
        _notifier = notifier;
        _suppliersRepository = suppliersRepository;
        _restaurantRepository = restaurantRepository;
        _addressesRepository = addressesRepository;
        _productRepository = productRepository;
    }

    public async Task<ResponseData<CnpjInfoDto>> ConsultaCNPJ(string cnpj)
    {
        var digits = OnlyDigits(cnpj);
        if (digits.Length != 14)
            return ResponseData<CnpjInfoDto>.Fail("CNPJ deve conter 14 dígitos.");

        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            using var response = await client.GetAsync($"https://receitaws.com.br/v1/cnpj/{digits}");
            if (response.StatusCode == (HttpStatusCode)429)
                return ResponseData<CnpjInfoDto>.Fail("A consulta de CNPJ ultrapassou de 3 vezes, aguarde 1 minuto...");

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();

            var json = JsonConvert.DeserializeAnonymousType(content, new
            {
                status = "",
                message = "",
                nome = "",
                fantasia = "",
                logradouro = "",
                numero = "",
                cep = "",
                email = "",
                telefone = ""
            });

            if (json is null || json.status == "ERROR")
                return ResponseData<CnpjInfoDto>.Fail(json?.message ?? "Não foi possível ver os dados do CNPJ informado");

            var info = new CnpjInfoDto(
                LegalName: json.nome ?? string.Empty,
                FantasyName: string.IsNullOrWhiteSpace(json.fantasia) ? json.nome ?? string.Empty : json.fantasia,
                Cep: OnlyDigits(json.cep),
                Street: json.logradouro ?? string.Empty,
                Number: json.numero ?? string.Empty,
                Phone: OnlyDigits(json.telefone?.Split('/')[0]),
                Email: json.email ?? string.Empty);

            return ResponseData<CnpjInfoDto>.Success("CNPJ encontrado!", info);
        }
        catch (Exception)
        {
            return ResponseData<CnpjInfoDto>.Fail("Não foi possível ver os dados do CNPJ informado");
        }
    }

    #region CRUD

    public async Task<ResponseData<string>> Add(SuppliersDto dto)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            dto = Normalize(dto);
            var invalid = Validate(dto);
            if (invalid is not null)
                return ResponseData<string>.Fail(invalid);

            var restaurant = await _restaurantRepository.GetById(dto.RestaurantId);
            if (restaurant is null)
                return ResponseData<string>.Fail("Falha ao buscar restaurante associado.");

            var supplierAdded = await _suppliersRepository.GetByCnpj(dto.Cnpj, restaurant.Id);
            if (supplierAdded is not null)
            {
                if (supplierAdded.IsDeleted)
                    return await ApplyChangesAsync(supplierAdded, dto, "Fornecedor adicionado com sucesso!");

                return ResponseData<string>.Fail("Fornecedor já adicionado para esse restaurante.");
            }

            var address = await GetOrCreateAddressAsync(dto.Address);
            var products = await _productRepository.GetByIdsAsync(dto.Products.Select(p => p.Id), restaurant.Id);

            var supplier = new Suppliers(dto, restaurant, address) { Products = products };
            await _suppliersRepository.Add(supplier);

            _notifier.Notify(DataArea.Suppliers);
            return ResponseData<string>.Success("Fornecedor adicionado com sucesso!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível salvar o fornecedor. Tente novamente."));
        }
    }

    public async Task<ResponseData<string>> Update(Guid supplierId, SuppliersDto dto)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            dto = Normalize(dto);
            var invalid = Validate(dto);
            if (invalid is not null)
                return ResponseData<string>.Fail(invalid);

            var supplier = await _suppliersRepository.GetByIdAsync(supplierId);
            if (supplier is null || supplier.RestaurantId != dto.RestaurantId)
                return ResponseData<string>.Fail("Fornecedor não encontrado.");

            return await ApplyChangesAsync(supplier, dto, "Fornecedor editado com sucesso!");
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível salvar o fornecedor. Tente novamente."));
        }
    }

    public async Task<ResponseData<string>> Delete(Guid supplierId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var supplier = await _suppliersRepository.GetByIdAsync(supplierId);
            if (supplier is null)
                return ResponseData<string>.Fail("Fornecedor não encontrado.");

            await _suppliersRepository.SoftDelete(supplier);
            _notifier.Notify(DataArea.Suppliers);
            return ResponseData<string>.Success("Fornecedor removido com sucesso!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível excluir o fornecedor. Tente novamente."));
        }
    }

    public async Task<ResponseData<List<Suppliers>>> FindAll(Guid restaurantId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var suppliers = await _suppliersRepository.GetAllByRestaurantAsync(restaurantId);
            return ResponseData<List<Suppliers>>.Success("Fornecedores carregados.", suppliers);
        }
        catch (Exception ex)
        {
            return ResponseData<List<Suppliers>>.Fail(ServiceErrors.Friendly(ex, "Não foi possível carregar os fornecedores."));
        }
    }

    public async Task<ResponseData<List<SupplierListDto>>> GetSuppliersToSelect(Guid restaurantId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var suppliers = await _suppliersRepository.GetAllByRestaurantAsync(restaurantId);
            var list = suppliers
                .Select(sp => new SupplierListDto(sp.Id, sp.DisplayName ?? sp.LegalName ?? string.Empty))
                .ToList();

            return ResponseData<List<SupplierListDto>>.Success("Fornecedores carregados.", list);
        }
        catch (Exception ex)
        {
            return ResponseData<List<SupplierListDto>>.Fail(ServiceErrors.Friendly(ex, "Não foi possível carregar os fornecedores."));
        }
    }

    #endregion

    #region Entrega

    public async Task<ResponseData<Suppliers>> GetSupplierInDelivery(Guid restaurantId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var supplier = await _suppliersRepository.GetInDeliveryAsync(restaurantId);
            return ResponseData<Suppliers>.Success(
                supplier is null ? "Nenhuma entrega em andamento." : "Entrega em andamento.", supplier);
        }
        catch (Exception ex)
        {
            return ResponseData<Suppliers>.Fail(ServiceErrors.Friendly(ex, "Não foi possível consultar a entrega em andamento."));
        }
    }

    public async Task<ResponseData<string>> DeclareDelivery(Guid supplierId, Guid restaurantId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var supplier = await _suppliersRepository.GetByIdAsync(supplierId);
            if (supplier is null || supplier.RestaurantId != restaurantId)
                return ResponseData<string>.Fail("Fornecedor não encontrado.");
            if (supplier.Status == SupplierStatus.IN_TRANSIT)
                return ResponseData<string>.Fail("Este fornecedor já está com uma entrega em andamento.");

            var current = await _suppliersRepository.GetInDeliveryAsync(restaurantId);
            if (current is not null)
                current.Status = SupplierStatus.AVAILABLE;

            supplier.Status = SupplierStatus.IN_TRANSIT;
            await _suppliersRepository.Update(supplier);

            _notifier.Notify(DataArea.Suppliers);
            return ResponseData<string>.Success($"Entrega de '{supplier.DisplayName}' definida!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível definir a entrega. Tente novamente."));
        }
    }

    public async Task<ResponseData<string>> FinishDelivery(Guid restaurantId)
    {
        try
        {
            using var _gate = await DbGate.EnterAsync();
            var current = await _suppliersRepository.GetInDeliveryAsync(restaurantId);
            if (current is null)
                return ResponseData<string>.Success("Nenhuma entrega em andamento.", null);

            current.Status = SupplierStatus.AVAILABLE;
            await _suppliersRepository.Update(current);
            _notifier.Notify(DataArea.Suppliers);
            return ResponseData<string>.Success($"Entrega de '{current.DisplayName}' encerrada.", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível encerrar a entrega. Tente novamente."));
        }
    }

    #endregion

    #region Helpers

    /// <summary>Atualiza um fornecedor já rastreado (dados, endereço e produtos) e persiste.</summary>
    private async Task<ResponseData<string>> ApplyChangesAsync(Suppliers supplier, SuppliersDto dto, string successMessage)
    {
        supplier.LegalName = dto.LegalName;
        supplier.DisplayName = dto.FantasyName;
        supplier.Email = dto.Email;
        supplier.PhoneNumber = dto.Phone;
        supplier.Deadline = dto.deadline;
        if (supplier.IsDeleted)
        {
            supplier.IsDeleted = false;
            supplier.Status = SupplierStatus.AVAILABLE;
        }

        var address = await GetOrCreateAddressAsync(dto.Address);
        supplier.Addresses ??= [];
        if (!supplier.Addresses.Any(a => a.Id == address.Id))
        {
            supplier.Addresses.Clear();
            supplier.Addresses.Add(address);
        }

        var products = await _productRepository.GetByIdsAsync(dto.Products.Select(p => p.Id), supplier.RestaurantId);
        supplier.Products ??= [];
        supplier.Products.Clear();
        supplier.Products.AddRange(products);

        await _suppliersRepository.Update(supplier);
        _notifier.Notify(DataArea.Suppliers);
        return ResponseData<string>.Success(successMessage, null);
    }

    /// <summary>Reaproveita o endereço com o mesmo CEP e número; senão cria um novo.</summary>
    private async Task<Addresses> GetOrCreateAddressAsync(AddressDto dto)
    {
        var existing = await _addressesRepository.GetByCep(dto.Cep);
        if (existing is not null && string.Equals(existing.Number, dto.Number, StringComparison.OrdinalIgnoreCase))
        {
            existing.Name = dto.Name;
            existing.Neighboorhood = dto.Neighborhood;
            existing.City = dto.City;
            existing.Complement = string.IsNullOrWhiteSpace(dto.Complement) ? null : dto.Complement;
            return existing;
        }

        var address = new Addresses(dto);
        await _addressesRepository.Add(address);
        return address;
    }

    private static SuppliersDto Normalize(SuppliersDto dto) => dto with
    {
        Cnpj = OnlyDigits(dto.Cnpj),
        Phone = OnlyDigits(dto.Phone),
        LegalName = dto.LegalName.Trim(),
        FantasyName = dto.FantasyName.Trim(),
        Email = dto.Email.Trim(),
        Address = dto.Address with
        {
            Cep = OnlyDigits(dto.Address.Cep),
            Name = dto.Address.Name.Trim(),
            Number = dto.Address.Number.Trim()
        }
    };

    private static string? Validate(SuppliersDto dto)
    {
        if (dto.Cnpj.Length != 14) return "CNPJ está incompleto e é obrigatório!";
        if (string.IsNullOrWhiteSpace(dto.FantasyName)) return "Nome do fornecedor é obrigatório!";
        if (string.IsNullOrWhiteSpace(dto.LegalName)) return "Razão social do fornecedor é obrigatória!";
        if (dto.Phone.Length is < 10 or > 11) return "Telefone está incompleto!";
        if (string.IsNullOrWhiteSpace(dto.Email)) return "Email é obrigatório!";
        if (dto.deadline <= 0) return "Não é possível adicionar um fornecedor com prazo inferior ou igual a zero.";
        if (dto.Address.Cep.Length != 8) return "CEP está incompleto e é obrigatório!";
        if (string.IsNullOrWhiteSpace(dto.Address.Name) || string.IsNullOrWhiteSpace(dto.Address.Number))
            return "Endereço e número são obrigatórios!";
        if (string.IsNullOrWhiteSpace(dto.Address.City) || string.IsNullOrWhiteSpace(dto.Address.Neighborhood))
            return "CEP informado é inválido e não existe.";
        return null;
    }

    private static string OnlyDigits(string? value)
        => new((value ?? string.Empty).Where(char.IsDigit).ToArray());

    #endregion
}
