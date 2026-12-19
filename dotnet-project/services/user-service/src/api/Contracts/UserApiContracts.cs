using System.ComponentModel.DataAnnotations;
using UserService.Domain;

namespace UserService.Api;

public record CreateUserApiRequest(
    [property: Required, MinLength(2), MaxLength(100)] string Name,
    [property: Required, EmailAddress] string Email,
    UserRole? Role);

public record UpdateUserApiRequest(
    [property: Required, MinLength(2), MaxLength(100)] string Name,
    [property: Required, EmailAddress] string Email,
    UserRole? Role,
    UserStatus? Status);
