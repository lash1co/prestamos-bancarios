using PrestamosBancarios.Application.DTOs;
using PrestamosBancarios.Domain.Entities;

namespace PrestamosBancarios.Application.Interfaces;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}

public interface ITokenService
{
    LoginResponse Create(User user);
}

public interface ILoanCache
{
    Task<IReadOnlyCollection<LoanDto>?> GetCustomerLoansAsync(Guid customerId, CancellationToken ct);
    Task SetCustomerLoansAsync(Guid customerId, IReadOnlyCollection<LoanDto> value, CancellationToken ct);
    void RemoveCustomerLoans(Guid customerId);
}
