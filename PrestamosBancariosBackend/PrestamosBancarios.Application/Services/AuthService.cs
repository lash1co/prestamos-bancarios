using PrestamosBancarios.Application.Common;
using PrestamosBancarios.Application.DTOs;
using PrestamosBancarios.Application.Interfaces;

namespace PrestamosBancarios.Application.Services;

public sealed class AuthService(IUserRepository users, IPasswordService passwords, ITokenService tokens)
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null || !user.IsActive || !passwords.Verify(user.PasswordHash, request.Password))
            throw new AppException(401, "invalid_credentials", "Correo o contraseña incorrectos.");
        return tokens.Create(user);
    }
}
