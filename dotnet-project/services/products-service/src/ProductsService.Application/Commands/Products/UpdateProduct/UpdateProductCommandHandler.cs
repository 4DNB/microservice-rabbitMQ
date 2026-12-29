namespace ProductsService.Application;

public sealed class UpdateProductCommandHandler(IProductRepository repository) : ICommandHandler<UpdateProductCommand, ProductDto?>
{
    public async Task<ProductDto?> HandleAsync(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null) return null;
        product.UpdateDetails(command.Command.Name, command.Command.Description, command.Command.Price,
            command.Command.Stock, command.Command.ImageUrl);
        await repository.UpdateAsync(product, cancellationToken);
        return ProductMappings.ToDto(product);
    }
}
