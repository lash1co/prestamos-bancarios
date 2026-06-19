using Microsoft.EntityFrameworkCore;
using PrestamosBancarios.Application.Interfaces;
using PrestamosBancarios.Domain.Entities;
using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancarios.Infrastructure.Persistence;

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct) => db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) => db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
    public async Task<IReadOnlyCollection<User>> ListAsync(CancellationToken ct) =>
        await db.Users.AsNoTracking().OrderBy(x => x.FirstName).ToArrayAsync(ct);
    public Task AddAsync(User user, CancellationToken ct) => db.Users.AddAsync(user, ct).AsTask();
}

public sealed class LoanRepository(AppDbContext db) : ILoanRepository
{
    public Task<Loan?> GetByIdAsync(Guid id, bool includeCustomer, CancellationToken ct)
    {
        IQueryable<Loan> query = db.Loans;
        if (includeCustomer) query = query.Include(x => x.Customer);
        return query.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyCollection<Loan>> ListByCustomerAsync(Guid customerId, CancellationToken ct) =>
        await db.Loans.AsNoTracking().Include(x => x.Customer)
            .Where(x => x.CustomerId == customerId).OrderByDescending(x => x.RequestedAtUtc).ToArrayAsync(ct);

    public async Task<IReadOnlyCollection<Loan>> ListAsync(LoanStatus? status, CancellationToken ct)
    {
        var query = db.Loans.AsNoTracking().Include(x => x.Customer).AsQueryable();
        if (status.HasValue) query = query.Where(x => x.Status == status);
        return await query.OrderByDescending(x => x.RequestedAtUtc).ToArrayAsync(ct);
    }

    public Task AddAsync(Loan loan, CancellationToken ct) => db.Loans.AddAsync(loan, ct).AsTask();
    public void SetOriginalRowVersion(Loan loan, byte[] rowVersion) => db.Entry(loan).Property(x => x.RowVersion).OriginalValue = rowVersion;
}

public sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            await action();
            await transaction.CommitAsync(ct);
        });
    }
}
