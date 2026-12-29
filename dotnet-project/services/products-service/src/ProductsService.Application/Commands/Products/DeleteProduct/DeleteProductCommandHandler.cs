namespace ProductsService.Application;

public sealed class DeleteProductCommandHandler(IProductRepository repository) : ICommandHandler<DeleteProductCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null) return false;
        repository.Remove(product);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
