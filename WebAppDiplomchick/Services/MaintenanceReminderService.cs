using Microsoft.EntityFrameworkCore;
using WebAppDiplomchick.Data;

namespace WebAppDiplomchick.Services;

public class MaintenanceReminderService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MaintenanceReminderService> _logger;

    public MaintenanceReminderService(IServiceScopeFactory scopeFactory, ILogger<MaintenanceReminderService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessReminders(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Maintenance reminder loop failed");
            }

            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
        }
    }

    private async Task ProcessReminders(CancellationToken stoppingToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;
        var until = now.AddHours(24);

        var due = await context.Maintenances
            .Include(x => x.Equipment)
            .Where(x => x.CompletedDate == null && x.ScheduledDate <= until)
            .ToListAsync(stoppingToken);

        foreach (var item in due)
        {
            var key = $"Reminder:Maintenance:{item.Id}:{now:yyyyMMddHH}";
            var exists = await context.EventLogs.AnyAsync(
                x => x.Action == "Reminder" && x.EntityType == "Maintenance" && x.EntityId == item.Id.ToString() && x.Details == key,
                stoppingToken);

            if (exists)
                continue;

            var state = item.ScheduledDate < now ? "Overdue" : "Upcoming";
            context.EventLogs.Add(new Models.EventLog
            {
                Action = "Reminder",
                EntityType = "Maintenance",
                EntityId = item.Id.ToString(),
                Details = key,
                UserLogin = "system",
                CreatedAt = DateTime.UtcNow
            });

            _logger.LogInformation("Maintenance reminder created for item {MaintenanceId} ({State})", item.Id, state);
        }

        await context.SaveChangesAsync(stoppingToken);
    }
}
