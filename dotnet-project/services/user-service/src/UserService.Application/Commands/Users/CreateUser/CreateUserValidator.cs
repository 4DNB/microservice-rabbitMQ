namespace UserService.Application;

public sealed class CreateUserValidator
{
    public IReadOnlyList<string> Validate(CreateUserCommand command)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length < 2)
            errors.Add("Name must contain at least 2 characters.");
        if (string.IsNullOrWhiteSpace(command.Email))
            errors.Add("Email is required.");
        else if (!command.Email.Contains('@'))
            errors.Add("Email is invalid.");
        return errors;
    }
}
