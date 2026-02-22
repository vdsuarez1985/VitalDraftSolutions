using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using VitalDraft.Core.Models;
using VitalDraft.Data;
using Microsoft.EntityFrameworkCore;

namespace VitalDraft.Core.Services;

public class ExportService
{
    private readonly VitalDraftDbContext _db;

    public ExportService(VitalDraftDbContext db)
    {
        _db = db;
        // EPPlus commercial/non-commercial license
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        // QuestPDF community license
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task ExportSessionsToExcelAsync(string filePath, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var query = _db.Sessions
            .Include(s => s.ProjectDiscipline).ThenInclude(d => d.Project).ThenInclude(p => p.Client)
            .AsQueryable();

        if (from.HasValue) query = query.Where(s => s.StartTime >= from.Value);
        if (to.HasValue) query = query.Where(s => s.StartTime <= to.Value);

        var sessions = await query.OrderByDescending(s => s.StartTime).ToListAsync(ct);

        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Sessions");

        // Headers
        var headers = new[] { "Date", "Client", "Project", "Discipline", "Start", "End", "Duration (h)", "Notes", "Manual" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }

        // Data
        for (int row = 0; row < sessions.Count; row++)
        {
            var s = sessions[row];
            var localStart = s.StartTime.ToLocalTime();
            ws.Cells[row + 2, 1].Value = localStart.ToString("yyyy-MM-dd");
            ws.Cells[row + 2, 2].Value = s.ProjectDiscipline?.Project?.Client?.Name ?? "";
            ws.Cells[row + 2, 3].Value = s.ProjectDiscipline?.Project?.Name ?? "";
            ws.Cells[row + 2, 4].Value = s.ProjectDiscipline?.Name ?? "";
            ws.Cells[row + 2, 5].Value = localStart.ToString("HH:mm");
            ws.Cells[row + 2, 6].Value = s.EndTime?.ToLocalTime().ToString("HH:mm") ?? "";
            ws.Cells[row + 2, 7].Value = Math.Round((double)s.DurationMinutes / 60.0, 2);
            ws.Cells[row + 2, 8].Value = s.Notes ?? "";
            ws.Cells[row + 2, 9].Value = s.IsManualEntry ? "Yes" : "No";
        }

        ws.Cells[ws.Dimension?.Address ?? "A1"].AutoFitColumns();

        await package.SaveAsAsync(new FileInfo(filePath), ct);
    }

    public async Task ExportSummaryToExcelAsync(string filePath, CancellationToken ct = default)
    {
        var clients = await _db.Clients
            .Include(c => c.Projects).ThenInclude(p => p.Disciplines).ThenInclude(d => d.Sessions)
            .Where(c => !c.IsArchived)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        using var package = new ExcelPackage();

        // Summary sheet
        var ws = package.Workbook.Worksheets.Add("Summary");
        ws.Cells[1, 1].Value = "Client";
        ws.Cells[1, 2].Value = "Projects";
        ws.Cells[1, 3].Value = "Total Hours";
        ws.Cells[1, 4].Value = "Total Revenue";
        for (int col = 1; col <= 4; col++) ws.Cells[1, col].Style.Font.Bold = true;

        int row = 2;
        foreach (var client in clients)
        {
            var totalHours = client.Projects
                .SelectMany(p => p.Disciplines)
                .SelectMany(d => d.Sessions)
                .Sum(s => s.DurationMinutes) / 60m;
            var totalRevenue = client.Projects
                .SelectMany(p => p.Disciplines)
                .Sum(d => d.AgreedPrice);

            ws.Cells[row, 1].Value = client.Name;
            ws.Cells[row, 2].Value = client.Projects.Count;
            ws.Cells[row, 3].Value = Math.Round((double)totalHours, 2);
            ws.Cells[row, 4].Value = totalRevenue;
            row++;
        }

        ws.Cells[ws.Dimension?.Address ?? "A1"].AutoFitColumns();

        await package.SaveAsAsync(new FileInfo(filePath), ct);
    }

    public async Task ExportSessionsToPdfAsync(string filePath, DateTime? from = null, DateTime? to = null, string freelancerName = "", CancellationToken ct = default)
    {
        var query = _db.Sessions
            .Include(s => s.ProjectDiscipline).ThenInclude(d => d.Project).ThenInclude(p => p.Client)
            .AsQueryable();
        if (from.HasValue) query = query.Where(s => s.StartTime >= from.Value);
        if (to.HasValue) query = query.Where(s => s.StartTime <= to.Value);
        var sessions = await query.OrderByDescending(s => s.StartTime).ToListAsync(ct);

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.Header().Text($"Work Sessions Report — {freelancerName}").SemiBold().FontSize(16);
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(1.5f);
                    });

                    table.Header(header =>
                    {
                        foreach (var h in new[] { "Date", "Client", "Project", "Discipline", "Hours" })
                            header.Cell().Background("#1976D2").Padding(4).Text(h).FontColor("#FFFFFF").Bold();
                    });

                    bool alt = false;
                    foreach (var s in sessions)
                    {
                        var bg = alt ? "#F5F5F5" : "#FFFFFF";
                        table.Cell().Background(bg).Padding(4).Text(s.StartTime.ToLocalTime().ToString("yyyy-MM-dd"));
                        table.Cell().Background(bg).Padding(4).Text(s.ProjectDiscipline?.Project?.Client?.Name ?? "");
                        table.Cell().Background(bg).Padding(4).Text(s.ProjectDiscipline?.Project?.Name ?? "");
                        table.Cell().Background(bg).Padding(4).Text(s.ProjectDiscipline?.Name ?? "");
                        table.Cell().Background(bg).Padding(4).Text(Math.Round((double)s.DurationMinutes / 60.0, 2).ToString("F2"));
                        alt = !alt;
                    }
                });

                page.Footer().AlignRight().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
            });
        });

        doc.GeneratePdf(filePath);
        await Task.CompletedTask;
    }
}
