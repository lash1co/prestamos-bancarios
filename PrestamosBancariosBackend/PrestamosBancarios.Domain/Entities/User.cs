using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancarios.Domain.Entities;

public sealed class User
{
    private User() { }

    public User(string firstName, string lastName, string email, string passwordHash, UserRole role)
    {
        Id = Guid.NewGuid();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
    }

    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<Loan> Loans { get; private set; } = [];

    public void SetActive(bool isActive) => IsActive = isActive;
}
