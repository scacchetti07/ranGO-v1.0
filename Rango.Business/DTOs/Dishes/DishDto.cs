namespace Rango.Business.DTOs.Dishes;

/// <summary>Dados do prato vindos da tela de cadastro/edição.</summary>
/// <param name="NewPhotoFilePath">Arquivo local (já otimizado) da nova foto; null mantém a atual.</param>
/// <param name="RemovePhoto">Remove a foto atual quando não há nova.</param>
public record DishDto(
    string Name,
    string? Description,
    decimal Price,
    Guid CategoryId,
    bool IsAvailable,
    List<Guid> ProductIds,
    Guid RestaurantId,
    string? NewPhotoFilePath = null,
    bool RemovePhoto = false)
{
}
