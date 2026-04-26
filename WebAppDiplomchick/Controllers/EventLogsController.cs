using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WebAppDiplomchick.Data;
using WebAppDiplomchick.DTOs;

namespace WebAppDiplomchick.Controllers;

[Authorize(Policy = "CanViewAudit")]
[ApiController]
[Route("api/event-logs")]
public class EventLogsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EventLogsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get(string? action, string? entityType, string? userLogin, DateTime? from, DateTime? to, int take = 100)
    {
        if (take < 1 || take > 1000)
            return BadRequest(new { message = "Parameter 'take' must be between 1 and 1000." });

        var query = _context.EventLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(x => x.Action == action);

        if (!string.IsNullOrWhiteSpace(entityType))
            query = query.Where(x => x.EntityType == entityType);

        if (!string.IsNullOrWhiteSpace(userLogin))
            query = query.Where(x => x.UserLogin == userLogin);

        if (from.HasValue)
            query = query.Where(x => x.CreatedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.CreatedAt <= to.Value);

        var result = await query
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .Select(x => new EventLogReadDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserLogin = x.UserLogin,
                Action = x.Action,
                EntityType = x.EntityType,
                EntityId = x.EntityId,
                Details = x.Details,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("export/pdf")]
    public async Task<IActionResult> ExportPdf(string? action, string? entityType, string? userLogin, DateTime? from, DateTime? to, int take = 200)
    {
        if (take < 1 || take > 1000)
            return BadRequest(new { message = "Parameter 'take' must be between 1 and 1000." });

        var query = _context.EventLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(x => x.Action == action);

        if (!string.IsNullOrWhiteSpace(entityType))
            query = query.Where(x => x.EntityType == entityType);

        if (!string.IsNullOrWhiteSpace(userLogin))
            query = query.Where(x => x.UserLogin == userLogin);

        if (from.HasValue)
            query = query.Where(x => x.CreatedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.CreatedAt <= to.Value);

        var rows = await query
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .Select(x => new EventLogReadDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserLogin = x.UserLogin,
                Action = x.Action,
                EntityType = x.EntityType,
                EntityId = x.EntityId,
                Details = x.Details,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        var generatedAt = DateTime.UtcNow;
        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(20);
                page.Size(PageSizes.A4.Landscape());

                page.Header().Text("Журнал событий системы")
                    .FontSize(18)
                    .Bold();

                page.Content().Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Text($"Сформировано (UTC): {generatedAt:yyyy-MM-dd HH:mm:ss}");

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(120);
                            columns.ConstantColumn(90);
                            columns.ConstantColumn(90);
                            columns.ConstantColumn(90);
                            columns.ConstantColumn(70);
                            columns.RelativeColumn(3);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Дата");
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Пользователь");
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Действие");
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Сущность");
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("ID");
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Детали");
                        });

                        foreach (var row in rows)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.CreatedAt.ToString("yyyy-MM-dd HH:mm"));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.UserLogin ?? "-");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.Action);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.EntityType);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.EntityId ?? "-");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.Details ?? "-");
                        }
                    });
                });
            });
        }).GeneratePdf();

        return File(pdf, "application/pdf", $"event-logs-{generatedAt:yyyyMMdd-HHmm}.pdf");
    }
}
