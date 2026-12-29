using Microsoft.AspNetCore.Mvc;
using UserService.Application;

namespace UserService.Api;

[ApiController]
[Route("api/v1/users")]
public sealed class UsersController(
    IQueryHandler<GetAllUsersQuery, IReadOnlyList<UserDto>> getUsers,
    IQueryHandler<GetUserByIdQuery, UserDto?> getUser,
    ICommandHandler<CreateUserCommand, UserDto?> createUser,
    ICommandHandler<UpdateUserCommandForId, UserUpdateResult> updateUser,
    ICommandHandler<DeleteUserCommand, bool> deleteUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await getUsers.HandleAsync(new GetAllUsersQuery(), cancellationToken));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<UserDto>> Get(long id, CancellationToken cancellationToken)
    {
        var user = await getUser.HandleAsync(new GetUserByIdQuery(id), cancellationToken);
        return user is null
            ? NotFound(new { message = "Usuario no encontrado" })
            : Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(
        [FromBody] CreateUserApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateUserCommand(request.Name, request.Email, request.Role);
        var user = await createUser.HandleAsync(command, cancellationToken);
        if (user is null)
            return Conflict(new { message = "Ya existe un usuario con ese correo electrónico" });

        return Created($"/api/v1/users/{user.Id}", user);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<UserDto>> Update(
        long id,
        [FromBody] UpdateUserApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserCommand(request.Name, request.Email, request.Role, request.Status);
        var result = await updateUser.HandleAsync(new UpdateUserCommandForId(id, command), cancellationToken);
        if (result.Status == UserUpdateStatus.NotFound)
            return NotFound(new { message = "Usuario no encontrado" });
        if (result.Status == UserUpdateStatus.EmailAlreadyExists)
        {
            return Conflict(new { message = "Ya existe un usuario con ese correo electrónico" });
        }

        var updatedUser = result.User
            ?? throw new InvalidOperationException("The update operation completed without returning a user.");
        return Ok(updatedUser);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken) =>
        await deleteUser.HandleAsync(new DeleteUserCommand(id), cancellationToken)
            ? NoContent()
            : NotFound(new { message = "Usuario no encontrado" });
}
