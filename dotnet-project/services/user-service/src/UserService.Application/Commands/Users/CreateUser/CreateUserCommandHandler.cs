using UserService.Domain;

namespace UserService.Application;

public sealed class CreateUserCommandHandler(IUserRepository repository, CreateUserValidator validator)
    : ICommandHandler<CreateUserCommand, UserDto?>
{
    public async Task<UserDto?> HandleAsync(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var validationErrors = validator.Validate(command);
        if (validationErrors.Count > 0)
            throw new CreateUserValidationException(validationErrors);

        var email = command.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(email, null, cancellationToken))
            return null;

        var user = new User { Name = command.Name.Trim(), Email = email, Role = command.Role ?? UserRole.CUSTOMER };
        await repository.AddAsync(user, cancellationToken);
        return UserMappings.ToDto(user);
    }
}

public sealed class CreateUserValidationException(IReadOnlyList<string> errors)
    : Exception(string.Join(" ", errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}
