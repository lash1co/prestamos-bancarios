using Microsoft.Extensions.Caching.Memory;
using PrestamosBancarios.Application.DTOs;
using PrestamosBancarios.Application.Interfaces;

namespace PrestamosBancarios.Infrastructure.Caching;

public sealed class MemoryLoanCache(IMemoryCache cache) : ILoanCache
{
    public Task<IReadOnlyCollection<LoanDto>?> GetCustomerLoansAsync(Guid customerId, CancellationToken ct) =>
        Task.FromResult(cache.Get<IReadOnlyCollection<LoanDto>>(Key(customerId)));

    public Task SetCustomerLoansAsync(Guid customerId, IReadOnlyCollection<LoanDto> value, CancellationToken ct)
    {
        cache.Set(Key(customerId), value, TimeSpan.FromMinutes(5));
        return Task.CompletedTask;
    }

    public void RemoveCustomerLoans(Guid customerId) => cache.Remove(Key(customerId));
    private static string Key(Guid customerId) => $"customer:{customerId}:loans";
}
