namespace ProductsService.Application;

public sealed class GetProductByIdQueryHandler(IProductRepository repository) : IQueryHandler<GetProductByIdQuery, ProductDto?>
{
    public async Task<ProductDto?> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(query.Id, cancellationToken);
        return product is null ? null : ProductMappings.ToDto(product);
    }
}
