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
[Route("api/spare-parts")]
public class SparePartsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IEventLogService _eventLog;

    public SparePartsController(AppDbContext context, IEventLogService eventLog)
    {
        _context = context;
        _eventLog = eventLog;
    }

    [HttpGet]
    public async Task<IActionResult> Get(string? search, bool? lowStockOnly)
    {
        var query = _context.SpareParts
            .Include(x => x.Equipment)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.PartNumber.Contains(search));
        }

        if (lowStockOnly == true)
            query = query.Where(x => x.QuantityInStock <= x.MinimumRequired);

        var result = await query
            .OrderBy(x => x.Name)
            .Select(x => new SparePartReadDto
            {
                Id = x.Id,
                Name = x.Name,
                PartNumber = x.PartNumber,
                QuantityInStock = x.QuantityInStock,
                MinimumRequired = x.MinimumRequired,
                IsLowStock = x.QuantityInStock <= x.MinimumRequired,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.Equipment != null ? x.Equipment.Name : null,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var result = await _context.SpareParts
            .Include(x => x.Equipment)
            .Where(x => x.QuantityInStock <= x.MinimumRequired)
            .OrderBy(x => x.QuantityInStock)
            .Select(x => new SparePartReadDto
            {
                Id = x.Id,
                Name = x.Name,
                PartNumber = x.PartNumber,
                QuantityInStock = x.QuantityInStock,
                MinimumRequired = x.MinimumRequired,
                IsLowStock = true,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.Equipment != null ? x.Equipment.Name : null,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "CanManageAssets")]
    public async Task<IActionResult> Create([FromBody] SparePartCreateDto dto)
    {
        if (dto.EquipmentId.HasValue)
        {
            var exists = await _context.Equipments.AnyAsync(x => x.Id == dto.EquipmentId.Value);
            if (!exists)
                return BadRequest(new { message = "Equipment does not exist." });
        }

        var item = new SparePart
        {
            Name = dto.Name.Trim(),
            PartNumber = dto.PartNumber.Trim(),
            QuantityInStock = dto.QuantityInStock,
            MinimumRequired = dto.MinimumRequired,
            EquipmentId = dto.EquipmentId,
            UpdatedAt = DateTime.UtcNow
        };

        _context.SpareParts.Add(item);
        await _context.SaveChangesAsync();
        await _eventLog.LogAsync(HttpContext, "Create", "SparePart", item.Id.ToString(), $"Created spare part {item.Name}");

        return Created($"/api/spare-parts/{item.Id}", new { item.Id });
    }

    [HttpPut("{id:int}/restock")]
    [Authorize(Policy = "CanManageAssets")]
    public async Task<IActionResult> Restock(int id, [FromBody] SparePartAdjustStockDto dto)
    {
        var item = await _context.SpareParts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return NotFound(new { message = "Spare part not found." });

        item.QuantityInStock += dto.Amount;
        item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        await _eventLog.LogAsync(HttpContext, "Restock", "SparePart", id.ToString(), $"Added {dto.Amount} units");

        return Ok(new { item.Id, item.QuantityInStock });
    }

    [HttpPut("{id:int}/consume")]
    [Authorize(Policy = "CanManageAssets")]
    public async Task<IActionResult> Consume(int id, [FromBody] SparePartAdjustStockDto dto)
    {
        var item = await _context.SpareParts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return NotFound(new { message = "Spare part not found." });

        if (item.QuantityInStock < dto.Amount)
            return BadRequest(new { message = "Not enough stock." });

        item.QuantityInStock -= dto.Amount;
        item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        await _eventLog.LogAsync(HttpContext, "Consume", "SparePart", id.ToString(), $"Consumed {dto.Amount} units");

        return Ok(new { item.Id, item.QuantityInStock });
    }
}
