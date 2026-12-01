using Rango.Business.Models;

namespace Rango.Business.Interfaces.Repositories;

public interface IDishesRepository
{
    Task<List<Categories>> GetCategoriesAsync();
    Task AddCategoriesAsync(IEnumerable<Categories> categories);

    /// <summary>Cardápio do restaurante (rastreado); null se ainda não existir.</summary>
    Task<Menus?> GetMenuByRestaurantAsync(Guid restaurantId);
    Task AddMenuAsync(Menus menu);

    /// <summary>Pratos ativos do restaurante (somente leitura) com categoria e ingredientes.</summary>
    Task<List<Dishes>> GetAllByRestaurantAsync(Guid restaurantId);

    /// <summary>Prato ativo rastreado com cardápio, ingredientes e pedidos ativos (para editar/excluir).</summary>
    Task<Dishes?> GetByIdAsync(Guid dishId);

    /// <summary>Pratos rastreados do restaurante (para vincular a pedidos); os excluídos só com <paramref name="includeDeleted"/>.</summary>
    Task<List<Dishes>> GetByIdsAsync(IEnumerable<Guid> dishIds, Guid restaurantId, bool includeDeleted = false);

    /// <summary>Verifica se já existe prato ativo com o mesmo nome no cardápio.</summary>
    Task<bool> ExistsWithNameAsync(string name, Guid menuId, Guid? ignoreDishId = null);

    Task Add(Dishes dish);
    Task Update(Dishes dish);

    /// <summary>Exclusão lógica (is_deleted = true).</summary>
    Task SoftDelete(Dishes dish);
}
