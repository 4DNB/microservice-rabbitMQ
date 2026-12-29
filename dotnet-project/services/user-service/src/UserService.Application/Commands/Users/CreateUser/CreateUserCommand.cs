using UserService.Domain;

namespace UserService.Application;

public record CreateUserCommand(string Name, string Email, UserRole? Role);
