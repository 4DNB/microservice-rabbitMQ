using ProductsService.Domain;

namespace ProductsService.Application;

public sealed class CreateProductCommandHandler(IProductRepository repository) : ICommandHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = Product.Create(command.Command.Name, command.Command.Description, command.Command.Price,
            command.Command.Stock, command.Command.ImageUrl);
        var created = await repository.AddAsync(product, cancellationToken);
        return ProductMappings.ToDto(created);
    }
}
