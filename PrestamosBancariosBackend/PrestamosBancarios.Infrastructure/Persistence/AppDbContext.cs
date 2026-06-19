using Microsoft.EntityFrameworkCore;
using PrestamosBancarios.Domain.Entities;
using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancarios.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var adminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var customerId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        builder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(180).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            entity.HasData(
                new
                {
                    Id = adminId, FirstName = "Admin", LastName = "Sistema", Email = "admin@prestamos.com",
                    PasswordHash = "100000.UHJlc3RhbW9zU2VlZFNhbHQ=.PrdlmE2yMB4t+sL7qebEUYlPrz0bKTT3N6TT/Yd7lkg=",
                    Role = UserRole.Admin, IsActive = true
                },
                new
                {
                    Id = customerId, FirstName = "Cliente", LastName = "Demo", Email = "cliente@prestamos.com",
                    PasswordHash = "100000.UHJlc3RhbW9zU2VlZFNhbHQ=.4eGzbRfkq4fYuipPZQcib6ijMI2xRRbDcT/2f/mwzL8=",
                    Role = UserRole.Customer, IsActive = true
                });
        });

        builder.Entity<Loan>(entity =>
        {
            entity.ToTable("Loans");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.RejectionReason).HasMaxLength(500);
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasOne(x => x.Customer).WithMany(x => x.Loans).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.CustomerId, x.Status });
        });
    }
}
