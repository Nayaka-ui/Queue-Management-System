using ATTSystems.QMS.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin")]

    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // DASHBOARD REPORT

public async Task<IActionResult> Index(
    DateTime? fromDate,
    DateTime? toDate)
        {
            var from =
                fromDate ?? DateTime.Today;

            var to =
                toDate ?? DateTime.Today;

            // BASE QUERY

            var queueQuery =
                _context.QueueTokens
                    .Where(x =>
                        x.CreatedDate.Date >= from.Date
                        &&
                        x.CreatedDate.Date <= to.Date);

            // TOTAL TOKENS

            var totalTokens =
                await queueQuery
                    .CountAsync();

            // WAITING

            var waitingCount =
                await queueQuery
                    .Where(x => x.StatusId == 1)
                    .CountAsync();

            // CALLED

            var calledCount =
                await queueQuery
                    .Where(x => x.StatusId == 2)
                    .CountAsync();

            // COMPLETED

            var completedCount =
                await queueQuery
                    .Where(x => x.StatusId == 3)
                    .CountAsync();

            // SKIPPED

            var skippedCount =
                await queueQuery
                    .Where(x => x.StatusId == 4)
                    .CountAsync();

            // DEPARTMENT REPORT

            var departmentReport =
                await queueQuery
                    .Include(x => x.Department)
                    .Where(x => x.Department != null)
                    .GroupBy(x =>
                        x.Department.DepartmentName)
                    .Select(g => new
                    {
                        Department = g.Key,

                        Count = g.Count()
                    })
                    .ToListAsync();

            // SERVICE REPORT

            var serviceReport =
                await queueQuery
                    .Include(x => x.Service)
                    .Where(x => x.Service != null)
                    .GroupBy(x =>
                        x.Service.ServiceName)
                    .Select(g => new
                    {
                        Service = g.Key,

                        Count = g.Count()
                    })
                    .ToListAsync();

            // VIEWBAGS

            ViewBag.TotalTokens =
                totalTokens;

            ViewBag.WaitingCount =
                waitingCount;

            ViewBag.CalledCount =
                calledCount;

            ViewBag.CompletedCount =
                completedCount;

            ViewBag.SkippedCount =
                skippedCount;

            ViewBag.DepartmentReport =
                departmentReport;

            ViewBag.ServiceReport =
                serviceReport;

            ViewBag.FromDate =
                from.ToString("yyyy-MM-dd");

            ViewBag.ToDate =
                to.ToString("yyyy-MM-dd");
            // COUNTER REPORT
            ViewBag.CounterReport = await queueQuery .Include(x => x.Counter) .Where(x => x.Counter != null) .GroupBy(x => x.Counter.CounterName) .Select(g => new { Counter = g.Key, Total = g.Count() }) .ToListAsync();
            // PRIORITY REPORT
            ViewBag.PriorityReport = await queueQuery .GroupBy(x => x.PriorityType) .Select(g => new { Priority = g.Key, Total = g.Count() }) .ToListAsync(); 
            // SKIPPED QUEUES
            ViewBag.SkippedQueues = await queueQuery .Include(x => x.Department) .Where(x => x.StatusId == 4) .OrderByDescending(x => x.Id) .Take(20) .ToListAsync(); 
            // RECENT QUEUES
            ViewBag.RecentQueues = await queueQuery .Include(x => x.Patient) .Include(x => x.Department) .OrderByDescending(x => x.Id) .Take(20) .ToListAsync();

            return View();
        }
        


public async Task<IActionResult> ExportExcel()
    {
        var queues =
            await _context.QueueTokens
                .Include(x => x.Department)
                .Include(x => x.Service)
                .Include(x => x.Patient)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

        using (var workbook =
            new XLWorkbook())
        {
            var worksheet =
                workbook.Worksheets
                    .Add("Queue Report");

            // HEADER

            worksheet.Cell(1, 1).Value =
                "Token";

            worksheet.Cell(1, 2).Value =
                "Patient";

            worksheet.Cell(1, 3).Value =
                "Department";

            worksheet.Cell(1, 4).Value =
                "Service";

            worksheet.Cell(1, 5).Value =
                "Priority";

            worksheet.Cell(1, 6).Value =
                "Status";

            worksheet.Cell(1, 7).Value =
                "Issued Time";

            int row = 2;

            foreach (var item in queues)
            {
                worksheet.Cell(row, 1).Value =
                    item.TokenNumber;

                worksheet.Cell(row, 2).Value =
                    item.Patient?.PatientName;

                worksheet.Cell(row, 3).Value =
                    item.Department?.DepartmentName;

                worksheet.Cell(row, 4).Value =
                    item.Service?.ServiceName;

                worksheet.Cell(row, 5).Value =
                    item.PriorityType;

                worksheet.Cell(row, 6).Value =
                    item.StatusId;

                worksheet.Cell(row, 7).Value =
                    item.IssuedTime.ToString();

                row++;
            }

            using (var stream =
                new MemoryStream())
            {
                workbook.SaveAs(stream);

                var content =
                    stream.ToArray();

                return File(
                    content,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "QueueReport.xlsx");
            }
        }
        }
     
public async Task<IActionResult> ExportPdf()
        {
            var queues =
                await _context.QueueTokens
                    .Include(x => x.Department)
                    .Include(x => x.Service)
                    .Include(x => x.Patient)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

            QuestPDF.Settings.License =
                LicenseType.Community;

            var pdf =
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(20);

                        // HEADER

                        page.Header()
                            .Text("Queue Management Report")
                            .FontSize(20)
                            .Bold();

                        // CONTENT

                        page.Content()
                            .Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                // HEADER

                                table.Header(header =>
                                {
                                    header.Cell().Text("Token");
                                    header.Cell().Text("Patient");
                                    header.Cell().Text("Department");
                                    header.Cell().Text("Service");
                                });

                                // ROWS

                                foreach (var item in queues)
                                {
                                    table.Cell()
                                        .Text(item.TokenNumber);

                                    table.Cell()
                                        .Text(item.Patient?.PatientName);

                                    table.Cell()
                                        .Text(item.Department?.DepartmentName);

                                    table.Cell()
                                        .Text(item.Service?.ServiceName);
                                }
                            });

                        // FOOTER

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Generated on ");

                                x.Span(DateTime.Now
                                    .ToString("dd-MM-yyyy hh:mm tt"));
                            });
                    });
                }).GeneratePdf();

            return File(
                pdf,
                "application/pdf",
                "QueueReport.pdf");
        }

    }
}
