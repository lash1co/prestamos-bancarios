using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrestamosBancarios.Application.DTOs;
using PrestamosBancarios.Application.Services;

namespace PrestamosBancariosBackend.Controllers;

[ApiController]
[Route("api/loans")]
[Authorize(Policy = "CustomerOnly")]
public sealed class LoansController(LoanService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<LoanDto>> Create(CreateLoanRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(UserId, request, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }
    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyCollection<LoanDto>>> Mine(CancellationToken ct) => Ok(await service.ListMineAsync(UserId, ct));
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        await service.CancelAsync(UserId, id, ct);
        return NoContent();
    }
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
