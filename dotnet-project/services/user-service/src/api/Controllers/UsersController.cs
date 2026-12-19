using Microsoft.AspNetCore.Mvc;
using UserService.Application;

namespace UserService.Api;

[ApiController]
[Route("api/v1/users")]
public sealed class UsersController(IUserApplicationService users) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await users.GetAllAsync(cancellationToken));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<UserResponse>> Get(long id, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(id, cancellationToken);
        return user is null
            ? NotFound(new { message = "Usuario no encontrado" })
            : Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(
        [FromBody] CreateUserApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateUserCommand(request.Name, request.Email, request.Role);
        var user = await users.CreateAsync(command, cancellationToken);
        if (user is null)
            return Conflict(new { message = "Ya existe un usuario con ese correo electrónico" });

        return Created($"/api/v1/users/{user.Id}", user);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<UserResponse>> Update(
        long id,
        [FromBody] UpdateUserApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserCommand(request.Name, request.Email, request.Role, request.Status);
        var result = await users.UpdateAsync(id, command, cancellationToken);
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
        await users.DeleteAsync(id, cancellationToken)
            ? NoContent()
            : NotFound(new { message = "Usuario no encontrado" });
}
