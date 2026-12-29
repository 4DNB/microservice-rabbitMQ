namespace OrderService.Application;

public sealed class CreateOrderValidator
{
    public IReadOnlyList<string> Validate(CreateOrderCommand command)
    {
        var errors = new List<string>();
        if (command.UserId <= 0) errors.Add("UserId must be positive.");
        if (string.IsNullOrWhiteSpace(command.CustomerName)) errors.Add("CustomerName is required.");
        if (string.IsNullOrWhiteSpace(command.CustomerEmail)) errors.Add("CustomerEmail is required.");
        if (command.Items is null || command.Items.Count == 0) errors.Add("At least one item is required.");
        return errors;
    }
}
