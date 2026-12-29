using UserService.Domain;

namespace UserService.Application;

public record UserDto(long Id, string Name, string Email, UserRole Role, UserStatus Status, DateTime CreatedAt, DateTime UpdatedAt);

internal static class UserMappings
{
    public static UserDto ToDto(User user) =>
        new(user.Id, user.Name, user.Email, user.Role, user.Status, user.CreatedAt, user.UpdatedAt);
}
