using UserService.Domain;

namespace UserService.Application;

public record UpdateUserCommand(string Name, string Email, UserRole? Role, UserStatus? Status);
public record UpdateUserCommandForId(long Id, UpdateUserCommand Command);

public enum UserUpdateStatus { Updated, NotFound, EmailAlreadyExists }
public record UserUpdateResult(UserUpdateStatus Status, UserDto? User = null);
