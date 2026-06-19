using PrestamosBancarios.Domain.Entities;
using PrestamosBancarios.Domain.Enums;
using PrestamosBancarios.Domain.Exceptions;

namespace PrestamosBancarios.UnitTests;

public sealed class LoanTests
{
    [Fact]
    public void New_loan_starts_pending()
    {
        var loan = new Loan(Guid.NewGuid(), 5_000_000, 24);
        Assert.Equal(LoanStatus.Pending, loan.Status);
    }

    [Theory]
    [InlineData(99_999, 12)]
    [InlineData(100_000, 0)]
    [InlineData(100_000, 361)]
    public void Invalid_terms_are_rejected(decimal amount, int months) =>
        Assert.Throws<DomainException>(() => new Loan(Guid.NewGuid(), amount, months));

    [Fact]
    public void Rejection_requires_reason()
    {
        var loan = new Loan(Guid.NewGuid(), 2_000_000, 12);
        Assert.Throws<DomainException>(() => loan.Decide(LoanStatus.Rejected, null));
    }

    [Fact]
    public void Approved_loan_cannot_be_decided_twice()
    {
        var loan = new Loan(Guid.NewGuid(), 2_000_000, 12);
        loan.Decide(LoanStatus.Approved, null);
        Assert.Throws<DomainException>(() => loan.Decide(LoanStatus.Rejected, "Cambio"));
    }

    [Fact]
    public void Rejection_sets_status_and_reason()
    {
        var loan = new Loan(Guid.NewGuid(), 2_000_000, 12);
        loan.Decide(LoanStatus.Rejected, "Capacidad insuficiente");
        Assert.Equal(LoanStatus.Rejected, loan.Status);
        Assert.Equal("Capacidad insuficiente", loan.RejectionReason);
    }
}
