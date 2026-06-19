using PrestamosBancarios.Infrastructure.Security;

namespace PrestamosBancarios.UnitTests;

public sealed class PasswordServiceTests
{
    [Fact]
    public void Hash_can_be_verified()
    {
        var service = new PasswordService();
        var hash = service.Hash("Valid123!");
        Assert.True(service.Verify(hash, "Valid123!"));
        Assert.False(service.Verify(hash, "Wrong123!"));
    }
}
