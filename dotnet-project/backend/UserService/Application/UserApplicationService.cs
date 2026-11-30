using UserService.Domain;

namespace UserService.Application;

public record CreateUserCommand(string Name, string Email, UserRole? Role);

public record UpdateUserCommand(
    string Name,
    string Email,
    UserRole? Role,
    UserStatus? Status);

public record UserResponse(
    long Id,
    string Name,
    string Email,
    UserRole Role,
    UserStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken);
    Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<bool> EmailExistsAsync(string email, long? excludingId, CancellationToken cancellationToken);
    Task AddAsync(User user, CancellationToken cancellationToken);
    Task UpdateAsync(User user, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    void Remove(User user);
}

public interface IUserApplicationService
{
    Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<UserResponse?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<UserResponse?> CreateAsync(CreateUserCommand command, CancellationToken cancellationToken);
    Task<UserUpdateResult> UpdateAsync(long id, UpdateUserCommand command, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
}

public enum UserUpdateStatus { Updated, NotFound, EmailAlreadyExists }
public record UserUpdateResult(UserUpdateStatus Status, UserResponse? User = null);

public sealed class UserApplicationService(IUserRepository repository) : IUserApplicationService
{
    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(ToResponse).ToList();

    public async Task<UserResponse?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : ToResponse(user);
    }

    public async Task<UserResponse?> CreateAsync(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(email, null, cancellationToken))
            return null;

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            Role = request.Role ?? UserRole.CUSTOMER
        };
        await repository.AddAsync(user, cancellationToken);
        return ToResponse(user);
    }

    public async Task<UserUpdateResult> UpdateAsync(
        long id,
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        if (user is null)
            return new UserUpdateResult(UserUpdateStatus.NotFound);

        var email = request.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(email, id, cancellationToken))
            return new UserUpdateResult(UserUpdateStatus.EmailAlreadyExists);

        user.Name = request.Name.Trim();
        user.Email = email;
        if (request.Role.HasValue)
            user.Role = request.Role.Value;
        if (request.Status.HasValue)
            user.Status = request.Status.Value;
        user.UpdatedAt = DateTime.UtcNow;

        await repository.UpdateAsync(user, cancellationToken);
        return new UserUpdateResult(UserUpdateStatus.Updated, ToResponse(user));
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        if (user is null)
            return false;

        repository.Remove(user);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static UserResponse ToResponse(User user) =>
        new(user.Id, user.Name, user.Email, user.Role, user.Status, user.CreatedAt, user.UpdatedAt);
}
