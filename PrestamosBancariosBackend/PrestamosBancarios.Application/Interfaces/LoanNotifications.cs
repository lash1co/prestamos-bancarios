namespace PrestamosBancarios.Application.Interfaces;

public interface ILoanNotificationService
{
    Task NotifyLoanCreatedAsync(Guid loanId, CancellationToken ct);
    Task NotifyLoanStatusChangedAsync(Guid customerId, Guid loanId, CancellationToken ct);
}
