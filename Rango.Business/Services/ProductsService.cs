using Rango.Business.DTOs;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;

namespace Rango.Business.Services;
public class ProductsService : IProductsService
{
    private readonly IProductRepository _productRepository;

    public ProductsService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Task<ResponseData<string>> AddProduct()
    {
        throw new NotImplementedException();
    }

    public Task<ResponseData<string>> DeleteProduct()
    {
        throw new NotImplementedException();
    }

    public Task<ResponseData<string>> UpdateProduct()
    {
        throw new NotImplementedException();
    }

    public Task<ResponseData<string>> UpdateProductLimits()
    {
        throw new NotImplementedException();
    }
}
