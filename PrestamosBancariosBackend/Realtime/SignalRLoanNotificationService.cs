using Microsoft.AspNetCore.SignalR;
using PrestamosBancarios.Application.Interfaces;

namespace PrestamosBancariosBackend.Realtime;

public sealed class SignalRLoanNotificationService(
    IHubContext<LoanHub> hubContext,
    ILogger<SignalRLoanNotificationService> logger) : ILoanNotificationService
{
    public Task NotifyLoanCreatedAsync(Guid loanId, CancellationToken ct) =>
        SendSafelyAsync(
            () => hubContext.Clients.Group(LoanHub.AdminGroup).SendAsync("LoanCreated", loanId, ct),
            "LoanCreated",
            loanId);

    public Task NotifyLoanStatusChangedAsync(Guid customerId, Guid loanId, CancellationToken ct) =>
        SendSafelyAsync(
            () => Task.WhenAll(
                hubContext.Clients.Group(LoanHub.CustomerGroup(customerId.ToString()))
                    .SendAsync("LoanStatusChanged", loanId, ct),
                hubContext.Clients.Group(LoanHub.AdminGroup)
                    .SendAsync("LoanStatusChanged", loanId, ct)),
            "LoanStatusChanged",
            loanId);

    private async Task SendSafelyAsync(Func<Task> send, string eventName, Guid loanId)
    {
        try
        {
            await send();
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "No fue posible enviar el evento SignalR {EventName} para el préstamo {LoanId}.",
                eventName,
                loanId);
        }
    }
}
