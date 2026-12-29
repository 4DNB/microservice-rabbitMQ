using UserService.Domain;

namespace UserService.Application;

public sealed class UpdateUserCommandHandler(IUserRepository repository) : ICommandHandler<UpdateUserCommandForId, UserUpdateResult>
{
    public async Task<UserUpdateResult> HandleAsync(UpdateUserCommandForId command, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (user is null)
            return new UserUpdateResult(UserUpdateStatus.NotFound);

        var email = command.Command.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(email, command.Id, cancellationToken))
            return new UserUpdateResult(UserUpdateStatus.EmailAlreadyExists);

        user.Name = command.Command.Name.Trim();
        user.Email = email;
        if (command.Command.Role.HasValue) user.Role = command.Command.Role.Value;
        if (command.Command.Status.HasValue) user.Status = command.Command.Status.Value;
        user.UpdatedAt = DateTime.UtcNow;
        await repository.UpdateAsync(user, cancellationToken);
        return new UserUpdateResult(UserUpdateStatus.Updated, UserMappings.ToDto(user));
    }
}
