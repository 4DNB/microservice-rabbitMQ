namespace UserService.Application;

public sealed class GetUserByIdQueryHandler(IUserRepository repository) : IQueryHandler<GetUserByIdQuery, UserDto?>
{
    public async Task<UserDto?> HandleAsync(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(query.Id, cancellationToken);
        return user is null ? null : UserMappings.ToDto(user);
    }
}
