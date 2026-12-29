namespace UserService.Application;

public sealed class GetAllUsersQueryHandler(IUserRepository repository) : IQueryHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> HandleAsync(GetAllUsersQuery query, CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(UserMappings.ToDto).ToList();
}
