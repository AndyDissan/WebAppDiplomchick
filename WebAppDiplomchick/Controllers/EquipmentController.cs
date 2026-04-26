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
[Route("api/equipment")]
public class EquipmentController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IEventLogService _eventLog;

    public EquipmentController(AppDbContext context, IEventLogService eventLog)
    {
        _context = context;
        _eventLog = eventLog;
    }

    [HttpGet]
    public async Task<IActionResult> Get(string? search, string? status)
    {
        var query = _context.Equipments
            .Include(x => x.Department)
            .Include(x => x.Supplier)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(x => x.Name.Contains(search) || x.SerialNumber.Contains(search));

        if (!string.IsNullOrEmpty(status))
            query = query.Where(x => x.Status == status);

        var result = await query
            .Select(x => new EquipmentReadDto
            {
                Id = x.Id,
                Name = x.Name,
                SerialNumber = x.SerialNumber,
                PurchaseDate = x.PurchaseDate,
                NextMaintenanceDate = x.NextMaintenanceDate,
                Status = x.Status,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department != null ? x.Department.Name : string.Empty,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier != null ? x.Supplier.Name : string.Empty
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "CanManageAssets")]
    public async Task<IActionResult> Create([FromBody] EquipmentCreateDto dto)
    {
        var departmentExists = await _context.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
        if (!departmentExists)
            return BadRequest(new { message = "Department does not exist." });

        var supplierExists = await _context.Suppliers.AnyAsync(s => s.Id == dto.SupplierId);
        if (!supplierExists)
            return BadRequest(new { message = "Supplier does not exist." });

        var eq = new Equipment
        {
            Name = dto.Name.Trim(),
            SerialNumber = dto.SerialNumber.Trim(),
            PurchaseDate = dto.PurchaseDate,
            NextMaintenanceDate = dto.NextMaintenanceDate,
            DepartmentId = dto.DepartmentId,
            SupplierId = dto.SupplierId
        };

        eq.Status = EquipmentStatusService.GetStatus(eq.NextMaintenanceDate);

        _context.Equipments.Add(eq);
        await _context.SaveChangesAsync();
        await _eventLog.LogAsync(HttpContext, "Create", "Equipment", eq.Id.ToString(), $"Created equipment {eq.Name}");

        var readDto = new EquipmentReadDto
        {
            Id = eq.Id,
            Name = eq.Name,
            SerialNumber = eq.SerialNumber,
            PurchaseDate = eq.PurchaseDate,
            NextMaintenanceDate = eq.NextMaintenanceDate,
            Status = eq.Status,
            DepartmentId = eq.DepartmentId,
            DepartmentName = (await _context.Departments.FirstAsync(d => d.Id == eq.DepartmentId)).Name,
            SupplierId = eq.SupplierId,
            SupplierName = (await _context.Suppliers.FirstAsync(s => s.Id == eq.SupplierId)).Name
        };

        return Created($"/api/equipment/{eq.Id}", readDto);
    }

    [HttpGet("calendar")]
    public async Task<IActionResult> GetCalendar()
    {
        var data = await _context.Equipments
            .Select(x => new
            {
                x.Name,
                x.SerialNumber,
                x.NextMaintenanceDate,
                Status =
                    x.NextMaintenanceDate == null ? "Active" :
                    x.NextMaintenanceDate < DateTime.Now ? "Critical" :
                    x.NextMaintenanceDate < DateTime.Now.AddDays(5) ? "Warning" :
                    "Active"
            })
            .ToListAsync();

        return Ok(data);
    }

}