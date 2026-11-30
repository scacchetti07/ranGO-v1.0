using Rango.Business.Enums;

namespace Rango.Business.DTOs.Products;
public record LimitsDto(int MinValue, int MaxValue, LimitsContext Context)
{ }
