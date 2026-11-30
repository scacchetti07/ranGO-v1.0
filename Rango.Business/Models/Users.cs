using Newtonsoft.Json;
using Rango.Business.Enums;
using System;
namespace Rango.Business.Models;

public class Users
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? PasswordHash { get; set; }
    public UserRole Role { get; set; }
    public Guid RestaurantId { get; set; }

    [JsonIgnore]
    public required Restaurants Restaurant { get; set; }

    public Users()
    {
        Id = Guid.NewGuid();
    }
}