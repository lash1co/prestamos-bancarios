using System.Net.Mail;
using PrestamosBancarios.Application.Common;
using PrestamosBancarios.Application.DTOs;
using PrestamosBancarios.Application.Interfaces;
using PrestamosBancarios.Domain.Entities;
using PrestamosBancarios.Domain.Enums;

namespace PrestamosBancarios.Application.Services;

public sealed class UserService(IUserRepository users, IPasswordService passwords, IUnitOfWork unitOfWork)
{
    public async Task<IReadOnlyCollection<UserDto>> ListAsync(CancellationToken ct) =>
        (await users.ListAsync(ct)).Select(Map).ToArray();

    public async Task<UserDto> CreateCustomerAsync(CreateUserRequest request, CancellationToken ct)
    {
        Validate(request);
        if (await users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct) is not null)
            throw new AppException(409, "email_exists", "El correo ya está registrado.");
        var user = new User(request.FirstName, request.LastName, request.Email, passwords.Hash(request.Password), UserRole.Customer);
        await users.AddAsync(user, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Map(user);
    }

    public async Task SetStatusAsync(Guid id, bool active, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(id, ct) ?? throw new AppException(404, "user_not_found", "Usuario no encontrado.");
        if (user.Role == UserRole.Admin && !active)
            throw new AppException(400, "admin_deactivation", "El administrador semilla no puede desactivarse.");
        user.SetActive(active);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static void Validate(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
            throw new AppException(400, "validation_error", "Nombre y apellido son obligatorios.");
        try { _ = new MailAddress(request.Email); }
        catch { throw new AppException(400, "validation_error", "El correo no es válido."); }
        if (request.Password.Length < 8 || !request.Password.Any(char.IsUpper) || !request.Password.Any(char.IsDigit))
            throw new AppException(400, "weak_password", "La contraseña debe tener 8 caracteres, una mayúscula y un número.");
    }

    private static UserDto Map(User user) =>
        new(user.Id, user.FirstName, user.LastName, user.Email, user.Role, user.IsActive);
}
