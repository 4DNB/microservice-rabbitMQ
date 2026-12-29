namespace UserService.Application;

public sealed class DeleteUserCommandHandler(IUserRepository repository) : ICommandHandler<DeleteUserCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteUserCommand command, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (user is null) return false;
        repository.Remove(user);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
