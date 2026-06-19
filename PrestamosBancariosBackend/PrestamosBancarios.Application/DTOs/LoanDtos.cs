using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancarios.Application.DTOs;

public sealed record CreateLoanRequest(decimal Amount, int TermInMonths);
public sealed record LoanDecisionRequest(LoanStatus Decision, string? Reason, string? RowVersion);
public sealed record LoanDto(
    Guid Id,
    string CustomerName,
    decimal Amount,
    int TermInMonths,
    LoanStatus Status,
    DateTime RequestedAtUtc,
    string? RejectionReason,
    string RowVersion);
public sealed record LoanListResult(IReadOnlyCollection<LoanDto> Items, int Total);
