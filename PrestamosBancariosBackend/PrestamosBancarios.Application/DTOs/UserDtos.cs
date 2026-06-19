using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancarios.Application.DTOs;

public sealed record UserDto(Guid Id, string FirstName, string LastName, string Email, UserRole Role, bool IsActive);
public sealed record CreateUserRequest(string FirstName, string LastName, string Email, string Password);
public sealed record SetUserStatusRequest(bool IsActive);
