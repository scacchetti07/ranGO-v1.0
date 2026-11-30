using Rango.Business.DTOs;
using Rango.Business.Models;

namespace Rango.Business.Interfaces.Services;
public interface IProductsService
{
    Task<ResponseData<string>> AddProduct();
    Task<ResponseData<string>> UpdateProduct();
    Task<ResponseData<string>> DeleteProduct();
    Task<ResponseData<string>> UpdateProductLimits();
}
