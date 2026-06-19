using PrestamosBancarios.Domain.Entities;
using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancarios.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<IReadOnlyCollection<User>> ListAsync(CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
}

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(Guid id, bool includeCustomer, CancellationToken ct);
    Task<IReadOnlyCollection<Loan>> ListByCustomerAsync(Guid customerId, CancellationToken ct);
    Task<IReadOnlyCollection<Loan>> ListAsync(LoanStatus? status, CancellationToken ct);
    Task AddAsync(Loan loan, CancellationToken ct);
    void SetOriginalRowVersion(Loan loan, byte[] rowVersion);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);
    Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct);
}
