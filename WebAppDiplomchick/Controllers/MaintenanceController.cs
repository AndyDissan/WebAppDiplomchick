using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppDiplomchick.Data;
using WebAppDiplomchick.DTOs;
using WebAppDiplomchick.Models;
using WebAppDiplomchick.Services;

namespace WebAppDiplomchick.Controllers;

[Authorize(Policy = "CanViewData")]
[ApiController]
[Route("api/maintenance")]
public class MaintenanceController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IEventLogService _eventLog;

    public MaintenanceController(AppDbContext context, IEventLogService eventLog)
    {
        _context = context;
        _eventLog = eventLog;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        string? status,
        int? equipmentId,
        DateTime? from,
        DateTime? to)
    {
        var query = _context.Maintenances
            .Include(x => x.Equipment)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);

        if (equipmentId.HasValue)
            query = query.Where(x => x.EquipmentId == equipmentId.Value);

        if (from.HasValue)
            query = query.Where(x => x.ScheduledDate >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.ScheduledDate <= to.Value);

        var result = await query
            .OrderBy(x => x.ScheduledDate)
            .Select(x => new MaintenanceReadDto
            {
                Id = x.Id,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.Equipment.Name,
                SerialNumber = x.Equipment.SerialNumber,
                ScheduledDate = x.ScheduledDate,
                CompletedDate = x.CompletedDate,
                Status = GetActualStatus(x.ScheduledDate, x.CompletedDate)
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("planned")]
    public async Task<IActionResult> GetPlanned([FromQuery] int days = 30)
    {
        if (days < 1 || days > 365)
            return BadRequest(new { message = "Days must be between 1 and 365." });

        var now = DateTime.Now;
        var end = now.AddDays(days);

        var result = await _context.Maintenances
            .Include(x => x.Equipment)
            .Where(x => x.CompletedDate == null && x.ScheduledDate >= now && x.ScheduledDate <= end)
            .OrderBy(x => x.ScheduledDate)
            .Select(x => new MaintenanceReadDto
            {
                Id = x.Id,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.Equipment.Name,
                SerialNumber = x.Equipment.SerialNumber,
                ScheduledDate = x.ScheduledDate,
                CompletedDate = x.CompletedDate,
                Status = "Planned"
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue()
    {
        var now = DateTime.Now;

        var result = await _context.Maintenances
            .Include(x => x.Equipment)
            .Where(x => x.CompletedDate == null && x.ScheduledDate < now)
            .OrderBy(x => x.ScheduledDate)
            .Select(x => new MaintenanceReadDto
            {
                Id = x.Id,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.Equipment.Name,
                SerialNumber = x.Equipment.SerialNumber,
                ScheduledDate = x.ScheduledDate,
                CompletedDate = x.CompletedDate,
                Status = "Overdue"
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotifications()
    {
        var now = DateTime.Now;

        var result = await _context.Maintenances
            .Include(x => x.Equipment)
            .Where(x => x.CompletedDate == null && x.ScheduledDate <= now.AddDays(5))
            .OrderBy(x => x.ScheduledDate)
            .Select(x => new MaintenanceNotificationDto
            {
                MaintenanceId = x.Id,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.Equipment.Name,
                ScheduledDate = x.ScheduledDate,
                DelayDays = x.ScheduledDate < now ? EF.Functions.DateDiffDay(x.ScheduledDate, now) : 0,
                Severity = x.ScheduledDate < now ? "Critical" :
                           x.ScheduledDate <= now.AddDays(2) ? "Warning" : "Info",
                Message = x.ScheduledDate < now
                    ? $"Maintenance is overdue for {x.Equipment.Name}"
                    : $"Maintenance is planned soon for {x.Equipment.Name}"
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "CanManageAssets")]
    public async Task<IActionResult> Create([FromBody] MaintenanceCreateDto dto)
    {
        var equipment = await _context.Equipments.FirstOrDefaultAsync(x => x.Id == dto.EquipmentId);
        if (equipment == null)
            return BadRequest(new { message = "Equipment does not exist." });

        var maintenance = new Maintenance
        {
            EquipmentId = dto.EquipmentId,
            ScheduledDate = dto.ScheduledDate,
            CompletedDate = null,
            Status = "Planned"
        };

        _context.Maintenances.Add(maintenance);

        if (equipment.NextMaintenanceDate == null || dto.ScheduledDate < equipment.NextMaintenanceDate)
            equipment.NextMaintenanceDate = dto.ScheduledDate;

        equipment.Status = EquipmentStatusService.GetStatus(equipment.NextMaintenanceDate);

        await _context.SaveChangesAsync();
        await _eventLog.LogAsync(HttpContext, "Create", "Maintenance", maintenance.Id.ToString(), $"Scheduled maintenance for equipment #{maintenance.EquipmentId}");

        var readDto = new MaintenanceReadDto
        {
            Id = maintenance.Id,
            EquipmentId = maintenance.EquipmentId,
            EquipmentName = equipment.Name,
            SerialNumber = equipment.SerialNumber,
            ScheduledDate = maintenance.ScheduledDate,
            CompletedDate = maintenance.CompletedDate,
            Status = maintenance.Status
        };

        return Created($"/api/maintenance/{maintenance.Id}", readDto);
    }

    [HttpPut("{id:int}/complete")]
    [Authorize(Policy = "CanManageAssets")]
    public async Task<IActionResult> Complete(int id, [FromBody] MaintenanceCompleteDto dto)
    {
        var maintenance = await _context.Maintenances
            .Include(x => x.Equipment)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (maintenance == null)
            return NotFound(new { message = "Maintenance item not found." });

        if (maintenance.CompletedDate != null)
            return BadRequest(new { message = "Maintenance is already completed." });

        maintenance.CompletedDate = dto.CompletedDate ?? DateTime.Now;
        maintenance.Status = "Completed";

        var nextPlannedDate = await _context.Maintenances
            .Where(x => x.EquipmentId == maintenance.EquipmentId && x.CompletedDate == null)
            .OrderBy(x => x.ScheduledDate)
            .Select(x => (DateTime?)x.ScheduledDate)
            .FirstOrDefaultAsync();

        maintenance.Equipment.NextMaintenanceDate = nextPlannedDate;
        maintenance.Equipment.Status = EquipmentStatusService.GetStatus(nextPlannedDate);

        await _context.SaveChangesAsync();
        await _eventLog.LogAsync(HttpContext, "Complete", "Maintenance", maintenance.Id.ToString(), $"Completed maintenance for equipment #{maintenance.EquipmentId}");

        return Ok(new MaintenanceReadDto
        {
            Id = maintenance.Id,
            EquipmentId = maintenance.EquipmentId,
            EquipmentName = maintenance.Equipment.Name,
            SerialNumber = maintenance.Equipment.SerialNumber,
            ScheduledDate = maintenance.ScheduledDate,
            CompletedDate = maintenance.CompletedDate,
            Status = maintenance.Status
        });
    }

    private static string GetActualStatus(DateTime scheduledDate, DateTime? completedDate)
    {
        if (completedDate != null)
            return "Completed";

        if (scheduledDate < DateTime.Now)
            return "Overdue";

        return "Planned";
    }
}
