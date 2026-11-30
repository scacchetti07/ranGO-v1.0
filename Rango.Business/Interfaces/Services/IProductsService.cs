using Rango.Business.DTOs;
using Rango.Business.DTOs.Products;
using Rango.Business.Models;

namespace Rango.Business.Interfaces.Services;
public interface IProductsService
{
    Task<ResponseData<List<Products>>> GetProducts(Guid restaurantId);
    Task<ResponseData<string>> AddProduct(ProductDto product);

    /// <summary>Atualiza dados e limites do produto, localizado pelo GTIN (não editável) dentro do restaurante.</summary>
    Task<ResponseData<string>> UpdateProduct(ProductDto product);

    /// <summary>Exclusão lógica do produto.</summary>
    Task<ResponseData<string>> DeleteProduct(Guid productId, Guid restaurantId);

    /// <summary>Quitar produto: dá baixa de <paramref name="amount"/> no total em estoque.</summary>
    Task<ResponseData<Products>> WriteOffProduct(Guid productId, decimal amount, Guid restaurantId);
}
