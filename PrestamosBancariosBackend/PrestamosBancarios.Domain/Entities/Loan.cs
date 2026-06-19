using PrestamosBancarios.Domain.Enums;
using PrestamosBancarios.Domain.Exceptions;

namespace PrestamosBancarios.Domain.Entities;

public sealed class Loan
{
    private Loan() { }

    public Loan(Guid customerId, decimal amount, int termInMonths)
    {
        ValidateTerms(amount, termInMonths);
        Id = Guid.NewGuid();
        CustomerId = customerId;
        Amount = amount;
        TermInMonths = termInMonths;
        Status = LoanStatus.Pending;
        RequestedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public User Customer { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public int TermInMonths { get; private set; }
    public LoanStatus Status { get; private set; }
    public DateTime RequestedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public void Decide(LoanStatus decision, string? reason)
    {
        EnsurePending();
        if (decision is not (LoanStatus.Approved or LoanStatus.Rejected))
            throw new DomainException("La decisión debe ser Approved o Rejected.");
        if (decision == LoanStatus.Rejected && string.IsNullOrWhiteSpace(reason))
            throw new DomainException("El motivo de rechazo es obligatorio.");

        Status = decision;
        RejectionReason = decision == LoanStatus.Rejected ? reason!.Trim() : null;
    }

    public void Cancel(Guid customerId)
    {
        EnsurePending();
        if (CustomerId != customerId)
            throw new DomainException("No puede cancelar un préstamo de otro cliente.");
        Status = LoanStatus.Cancelled;
    }

    private void EnsurePending()
    {
        if (Status != LoanStatus.Pending)
            throw new DomainException("Solo se pueden modificar solicitudes pendientes.");
    }

    private static void ValidateTerms(decimal amount, int termInMonths)
    {
        if (amount < 100_000 || amount > 1_000_000_000)
            throw new DomainException("El monto debe estar entre 100.000 y 1.000.000.000.");
        if (termInMonths < 1 || termInMonths > 360)
            throw new DomainException("El plazo debe estar entre 1 y 360 meses.");
    }
}
