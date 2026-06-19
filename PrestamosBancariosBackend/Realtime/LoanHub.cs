using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PrestamosBancariosBackend.Realtime;

[Authorize]
public sealed class LoanHub : Hub
{
    public const string AdminGroup = "admins";
    public static string CustomerGroup(string customerId) => $"customer:{customerId}";

    public override async Task OnConnectedAsync()
    {
        var role = Context.User?.FindFirstValue(ClaimTypes.Role);
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (role == "Admin")
            await Groups.AddToGroupAsync(Context.ConnectionId, AdminGroup);
        else if (role == "Customer" && !string.IsNullOrWhiteSpace(userId))
            await Groups.AddToGroupAsync(Context.ConnectionId, CustomerGroup(userId));

        await base.OnConnectedAsync();
    }
}
