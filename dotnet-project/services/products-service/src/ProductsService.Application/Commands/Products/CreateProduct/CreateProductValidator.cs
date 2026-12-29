namespace ProductsService.Application;

public sealed class CreateProductValidator
{
    public IReadOnlyList<string> Validate(CreateProductCommand command)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(command.Command.Name))
            errors.Add("Name is required.");
        if (command.Command.Price < 0)
            errors.Add("Price cannot be negative.");
        if (command.Command.Stock < 0)
            errors.Add("Stock cannot be negative.");
        return errors;
    }
}
