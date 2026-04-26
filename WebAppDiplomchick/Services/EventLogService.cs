using System.Security.Claims;
using WebAppDiplomchick.Data;
using WebAppDiplomchick.Models;

namespace WebAppDiplomchick.Services;

public interface IEventLogService
{
    Task LogAsync(HttpContext? httpContext, string action, string entityType, string? entityId = null, string? details = null);
}

public class EventLogService : IEventLogService
{
    private readonly AppDbContext _context;

    public EventLogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(HttpContext? httpContext, string action, string entityType, string? entityId = null, string? details = null)
    {
        int? userId = null;
        string? userLogin = null;

        if (httpContext?.User?.Identity?.IsAuthenticated == true)
        {
            var idClaim = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            userLogin = httpContext.User.FindFirstValue(ClaimTypes.Name);

            if (int.TryParse(idClaim, out var parsedId))
                userId = parsedId;
        }

        var eventLog = new EventLog
        {
            UserId = userId,
            UserLogin = userLogin,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details,
            CreatedAt = DateTime.UtcNow
        };

        _context.EventLogs.Add(eventLog);
        await _context.SaveChangesAsync();
    }
}
