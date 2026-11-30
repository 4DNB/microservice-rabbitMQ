using Microsoft.EntityFrameworkCore;
using UserService.Application;
using UserService.Domain;

namespace UserService.Infrastructure;

internal sealed class UserRepository(UserDbContext dbContext) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken) =>
        (await dbContext.Users.AsNoTracking().ToListAsync(cancellationToken))
            .Select(ToDomain)
            .ToList();

    public async Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
        return user is null ? null : ToDomain(user);
    }

    public Task<bool> EmailExistsAsync(string email, long? excludingId, CancellationToken cancellationToken) =>
        dbContext.Users.AnyAsync(
            user => user.Email == email && (!excludingId.HasValue || user.Id != excludingId.Value),
            cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        var record = ToRecord(user);
        await dbContext.Users.AddAsync(record, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        user.Id = record.Id;
        user.CreatedAt = record.CreatedAt;
        user.UpdatedAt = record.UpdatedAt;
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        dbContext.Users.Update(ToRecord(user));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public void Remove(User user) => dbContext.Users.Remove(ToRecord(user));

    private static User ToDomain(UserRecord record) =>
        new()
        {
            Id = record.Id,
            Name = record.Name,
            Email = record.Email,
            Role = record.Role,
            Status = record.Status,
            CreatedAt = record.CreatedAt,
            UpdatedAt = record.UpdatedAt
        };

    private static UserRecord ToRecord(User user) =>
        new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Status = user.Status,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
}
