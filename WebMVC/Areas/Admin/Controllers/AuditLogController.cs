using ClosedXML.Excel;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;

[Area("Admin")]
public class AuditLogController : Controller
{
    private readonly AppDbContext _context;

    public AuditLogController(AppDbContext context)
    {
        _context = context;
    }
public async Task<IActionResult> Index(int? page)
{
    int pageSize = 20;
    int pageNumber = page ?? 1;

    var query = _context.AuditLogs
        .OrderByDescending(x => x.CreatedAt);

    var pagedLogs = await query.ToPagedListAsync(pageNumber, pageSize);

    return View(pagedLogs);
}

public async Task<IActionResult> Details(int id)
    {
        var log = await _context.AuditLogs.FindAsync(id);
        if (log == null) return NotFound();
        return View(log);
    }

    [HttpGet]
    public async Task<IActionResult> ExportExcel()
    {
        var logs = await _context.AuditLogs
            .OrderByDescending(x => x.CreatedAt)
            .Take(1000)
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("AuditLogs");

        ws.Cell(1, 1).Value = "Time";
        ws.Cell(1, 2).Value = "User";
        ws.Cell(1, 3).Value = "Action";
        ws.Cell(1, 4).Value = "Entity";
        ws.Cell(1, 5).Value = "EntityId";
        ws.Cell(1, 6).Value = "IP";

        int row = 2;
        foreach (var log in logs)
        {
            ws.Cell(row, 1).Value = log.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss");
            ws.Cell(row, 2).Value = log.Username;
            ws.Cell(row, 3).Value = log.Action;
            ws.Cell(row, 4).Value = log.EntityName;
            ws.Cell(row, 5).Value = log.EntityId;
            ws.Cell(row, 6).Value = log.IpAddress;
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"AuditLogs_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }
}
