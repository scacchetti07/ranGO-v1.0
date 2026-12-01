using Rango.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rango.Business.DTOs.Products;
public record ProductDto(
    string Gtin, 
    string Name, 
    Guid? SupplierId, 
    decimal Price, 
    MeasureUnity Measure, 
    DateOnly Validity, 
    List<LimitsDto> Limits,
    Guid RestaurantId,
    decimal Quantity = 0,
    string? Description = null)
{}
