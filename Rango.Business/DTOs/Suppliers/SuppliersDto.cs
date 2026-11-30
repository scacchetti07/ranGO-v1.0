using Rango.Business.DTOs.Adresses;
using Rango.Business.DTOs.Products;

namespace Rango.Business.DTOs.Suppliers;
public record SuppliersDto(
    string Name,
    string Cnpj,
    List<ProductToSupplierDto> Products,
    int deadline,
    AddressDto Address,
    string Phone,
    bool IsWhatsapp,
    string Email)
{ }
