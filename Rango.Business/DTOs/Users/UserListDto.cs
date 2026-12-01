using Rango.Business.Enums;

namespace Rango.Business.DTOs.Users;

public record UserListDto(Guid Id, string FullName, UserRole Role)
{
}
