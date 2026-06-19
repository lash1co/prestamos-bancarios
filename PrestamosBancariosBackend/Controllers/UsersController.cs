using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrestamosBancarios.Application.DTOs;
using PrestamosBancarios.Application.Services;

namespace PrestamosBancariosBackend.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Policy = "AdminOnly")]
public sealed class UsersController(UserService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<UserDto>>> List(CancellationToken ct) => Ok(await service.ListAsync(ct));
    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(CreateUserRequest request, CancellationToken ct)
    {
        var created = await service.CreateCustomerAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> SetStatus(Guid id, SetUserStatusRequest request, CancellationToken ct)
    {
        await service.SetStatusAsync(id, request.IsActive, ct);
        return NoContent();
    }
}
