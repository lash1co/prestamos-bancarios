using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrestamosBancarios.Application.DTOs;
using PrestamosBancarios.Application.Services;
using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancariosBackend.Controllers;

[ApiController]
[Route("api/admin/loans")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminLoansController(LoanService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<LoanListResult>> List(
        [FromQuery] LoanStatus? status, CancellationToken ct = default) =>
        Ok(await service.ListAdminAsync(status, ct));
    [HttpPatch("{id:guid}/decision")]
    public async Task<ActionResult<LoanDto>> Decide(Guid id, LoanDecisionRequest request, CancellationToken ct) =>
        Ok(await service.DecideAsync(id, request, ct));
}
