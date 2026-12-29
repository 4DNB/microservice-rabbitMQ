namespace ProductsService.Application;

public sealed class GetAllProductsQueryHandler(IProductRepository repository) : IQueryHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> HandleAsync(GetAllProductsQuery query, CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(ProductMappings.ToDto).ToList();
}
