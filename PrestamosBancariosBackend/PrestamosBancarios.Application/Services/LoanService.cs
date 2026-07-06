using PrestamosBancarios.Application.Common;
using PrestamosBancarios.Application.DTOs;
using PrestamosBancarios.Application.Interfaces;
using PrestamosBancarios.Domain.Entities;
using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancarios.Application.Services;

public sealed class LoanService(
    ILoanRepository loans,
    IUserRepository users,
    IUnitOfWork unitOfWork,
    ILoanCache cache,
    ILoanNotificationService notifications)
{
    public async Task<LoanDto> CreateAsync(Guid customerId, CreateLoanRequest request, CancellationToken ct)
    {
        var customer = await users.GetByIdAsync(customerId, ct);
        if (customer is null || !customer.IsActive || customer.Role != UserRole.Customer)
            throw new AppException(403, "inactive_customer", "El cliente no está habilitado para solicitar préstamos.");

        var loan = new Loan(customerId, request.Amount, request.TermInMonths);
        await loans.AddAsync(loan, ct);
        await unitOfWork.SaveChangesAsync(ct);
        cache.RemoveCustomerLoans(customerId);
        await notifications.NotifyLoanCreatedAsync(loan.Id, ct);
        return Map(loan, $"{customer.FirstName} {customer.LastName}");
    }

    public async Task<IReadOnlyCollection<LoanDto>> ListMineAsync(Guid customerId, CancellationToken ct)
    {
        var cached = await cache.GetCustomerLoansAsync(customerId, ct);
        if (cached is not null) return cached;

        var result = (await loans.ListByCustomerAsync(customerId, ct))
            .Select(x => Map(x, $"{x.Customer.FirstName} {x.Customer.LastName}"))
            .ToArray();
        await cache.SetCustomerLoansAsync(customerId, result, ct);
        return result;
    }

    public async Task CancelAsync(Guid customerId, Guid id, CancellationToken ct)
    {
        var loan = await OwnedLoan(customerId, id, ct);
        loan.Cancel(customerId);
        await unitOfWork.SaveChangesAsync(ct);
        cache.RemoveCustomerLoans(customerId);
        await notifications.NotifyLoanStatusChangedAsync(customerId, id, ct);
    }

    public async Task<LoanListResult> ListAdminAsync(LoanStatus? status, CancellationToken ct)
    {
        var result = await loans.ListAsync(status, ct);
        var items = result.Select(x => Map(x, $"{x.Customer.FirstName} {x.Customer.LastName}")).ToArray();
        return new LoanListResult(items, items.Length);
    }

    public async Task<LoanDto> DecideAsync(Guid id, LoanDecisionRequest request, CancellationToken ct)
    {
        LoanDto? result = null;
        Guid customerId = default;
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var loan = await loans.GetByIdAsync(id, true, ct) ??
                       throw new AppException(404, "loan_not_found", "Préstamo no encontrado.");

            if (!string.IsNullOrWhiteSpace(request.RowVersion))
                loans.SetOriginalRowVersion(loan, Convert.FromBase64String(request.RowVersion));

            loan.Decide(request.Decision, request.Reason);
            await unitOfWork.SaveChangesAsync(ct);
            customerId = loan.CustomerId;
            result = Map(loan, $"{loan.Customer.FirstName} {loan.Customer.LastName}");
        }, ct);

        cache.RemoveCustomerLoans(customerId);
        await notifications.NotifyLoanStatusChangedAsync(customerId, id, ct);
        return result!;
    }

    private async Task<Loan> OwnedLoan(Guid customerId, Guid id, CancellationToken ct)
    {
        var loan = await loans.GetByIdAsync(id, true, ct);
        if (loan is null || loan.CustomerId != customerId)
            throw new AppException(404, "loan_not_found", "Préstamo no encontrado.");
        return loan;
    }

    public static LoanDto Map(Loan loan, string customerName) =>
        new(loan.Id, customerName, loan.Amount, loan.TermInMonths, loan.Status,
            loan.RequestedAtUtc, loan.RejectionReason, Convert.ToBase64String(loan.RowVersion));
}
