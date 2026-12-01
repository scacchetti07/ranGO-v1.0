using Rango.Business.DTOs;
using Rango.Business.DTOs.Dishes;
using Rango.Business.Models;

namespace Rango.Business.Interfaces.Services;

public interface IDishesService
{
    /// <summary>Categorias do cardápio. As padrão são criadas no primeiro uso.</summary>
    Task<ResponseData<List<Categories>>> GetCategories();

    /// <summary>Pratos do cardápio do restaurante, com categoria e ingredientes.</summary>
    Task<ResponseData<List<Dishes>>> GetDishes(Guid restaurantId);

    Task<ResponseData<string>> AddDish(DishDto dto);
    Task<ResponseData<string>> UpdateDish(Guid dishId, DishDto dto);

    /// <summary>Exclusão lógica do prato: sai do cardápio, mas continua nos pedidos já registrados.</summary>
    Task<ResponseData<string>> DeleteDish(Guid dishId, Guid restaurantId);
}
