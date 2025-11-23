using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    public class AttendanceLogsController : Controller
    {
        private readonly AppDbContext _context;

        public AttendanceLogsController(AppDbContext context)
        {
            _context = context;
        }

        // Check if user is logged in
        private bool CheckSession()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(userId) || (role != "Admin" && role != "Teacher"))
            {
                return false;
            }
            return true;
        }

        // GET: AttendanceLogs
        public async Task<IActionResult> Index(string? searchUser, DateTime? dateFrom, DateTime? dateTo, string? action)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var logsQuery = _context.AttendanceLogs
                    .Include(al => al.Attendance)
                        .ThenInclude(a => a.User)
                    .Include(al => al.PerformedBy)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(searchUser))
                {
                    logsQuery = logsQuery.Where(al =>
                        al.PerformedBy.Name.Contains(searchUser) ||
                        al.Attendance.User.Name.Contains(searchUser)
                    );
                }

                if (dateFrom.HasValue)
                {
                    logsQuery = logsQuery.Where(al => al.CreatedAt >= dateFrom.Value);
                }

                if (dateTo.HasValue)
                {
                    var dateToEnd = dateTo.Value.AddDays(1).AddSeconds(-1);
                    logsQuery = logsQuery.Where(al => al.CreatedAt <= dateToEnd);
                }

                if (!string.IsNullOrEmpty(action))
                {
                    if (Enum.TryParse<LogAction>(action, out var logAction))
                    {
                        logsQuery = logsQuery.Where(al => al.Action == logAction);
                    }
                }

                var logs = await logsQuery
                    .OrderByDescending(al => al.CreatedAt)
                    .Take(500) // Limit to last 500 logs for performance
                    .ToListAsync();

                // Pass filter values to view
                ViewBag.SearchUser = searchUser;
                ViewBag.DateFrom = dateFrom?.ToString("yyyy-MM-dd");
                ViewBag.DateTo = dateTo?.ToString("yyyy-MM-dd");
                ViewBag.Action = action;
                ViewBag.Username = HttpContext.Session.GetString("UserName");

                return View(logs);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading logs: {ex.Message}";
                return View(new List<AttendanceLog>());
            }
        }

        // GET: AttendanceLogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            if (id == null)
            {
                TempData["Error"] = "Log ID is required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var log = await _context.AttendanceLogs
                    .Include(al => al.Attendance)
                        .ThenInclude(a => a.User)
                    .Include(al => al.Attendance)
                        .ThenInclude(a => a.Subject)
                    .Include(al => al.PerformedBy)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (log == null)
                {
                    TempData["Error"] = "Log not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(log);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading log details: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Clear Old Logs (Admin only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearOldLogs(int daysOld = 90)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                TempData["Error"] = "Only administrators can clear logs.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var cutoffDate = DateTime.Now.AddDays(-daysOld);
                var oldLogs = await _context.AttendanceLogs
                    .Where(al => al.CreatedAt < cutoffDate)
                    .ToListAsync();

                if (oldLogs.Any())
                {
                    _context.AttendanceLogs.RemoveRange(oldLogs);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Successfully deleted {oldLogs.Count} logs older than {daysOld} days.";
                }
                else
                {
                    TempData["Info"] = $"No logs found older than {daysOld} days.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error clearing logs: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Export Logs to CSV
        public async Task<IActionResult> ExportToCsv(string? searchUser, DateTime? dateFrom, DateTime? dateTo, string? action)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var logsQuery = _context.AttendanceLogs
                    .Include(al => al.Attendance)
                        .ThenInclude(a => a.User)
                    .Include(al => al.Attendance)
                        .ThenInclude(a => a.Subject)
                    .Include(al => al.PerformedBy)
                    .AsQueryable();

                // Apply same filters as Index
                if (!string.IsNullOrEmpty(searchUser))
                {
                    logsQuery = logsQuery.Where(al =>
                        al.PerformedBy.Name.Contains(searchUser) ||
                        al.Attendance.User.Name.Contains(searchUser)
                    );
                }

                if (dateFrom.HasValue)
                {
                    logsQuery = logsQuery.Where(al => al.CreatedAt >= dateFrom.Value);
                }

                if (dateTo.HasValue)
                {
                    var dateToEnd = dateTo.Value.AddDays(1).AddSeconds(-1);
                    logsQuery = logsQuery.Where(al => al.CreatedAt <= dateToEnd);
                }

                if (!string.IsNullOrEmpty(action))
                {
                    if (Enum.TryParse<LogAction>(action, out var logAction))
                    {
                        logsQuery = logsQuery.Where(al => al.Action == logAction);
                    }
                }

                var logs = await logsQuery
                    .OrderByDescending(al => al.CreatedAt)
                    .ToListAsync();

                // Generate CSV
                var csv = new System.Text.StringBuilder();
                csv.AppendLine("ID,Action,Student,Subject,Performed By,Date/Time,IP Address,Reason");

                foreach (var log in logs)
                {
                    csv.AppendLine($"{log.Id}," +
                        $"\"{log.Action}\"," +
                        $"\"{log.Attendance?.User?.Name ?? "N/A"}\"," +
                        $"\"{log.Attendance?.Subject?.SubjectName ?? "N/A"}\"," +
                        $"\"{log.PerformedBy?.Name ?? "System"}\"," +
                        $"\"{log.CreatedAt:yyyy-MM-dd HH:mm:ss}\"," +
                        $"\"{log.IpAddress ?? "N/A"}\"," +
                        $"\"{log.Reason?.Replace("\"", "\"\"") ?? ""}\"");
                }

                var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
                var fileName = $"AttendanceLogs_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                return File(bytes, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error exporting logs: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Statistics
        public async Task<IActionResult> Statistics()
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var stats = new
                {
                    TotalLogs = await _context.AttendanceLogs.CountAsync(),
                    LogsToday = await _context.AttendanceLogs.CountAsync(al => al.CreatedAt.Date == DateTime.Today),
                    LogsThisWeek = await _context.AttendanceLogs.CountAsync(al => al.CreatedAt >= DateTime.Today.AddDays(-7)),
                    LogsThisMonth = await _context.AttendanceLogs.CountAsync(al => al.CreatedAt.Month == DateTime.Now.Month && al.CreatedAt.Year == DateTime.Now.Year),

                    CreateCount = await _context.AttendanceLogs.CountAsync(al => al.Action == LogAction.Create),
                    UpdateCount = await _context.AttendanceLogs.CountAsync(al => al.Action == LogAction.Update),
                    DeleteCount = await _context.AttendanceLogs.CountAsync(al => al.Action == LogAction.Delete),

                    TopPerformers = await _context.AttendanceLogs
                        .Include(al => al.PerformedBy)
                        .GroupBy(al => al.PerformedBy.Name)
                        .Select(g => new { Name = g.Key, Count = g.Count() })
                        .OrderByDescending(x => x.Count)
                        .Take(10)
                        .ToListAsync()
                };

                ViewBag.Statistics = stats;
                ViewBag.Username = HttpContext.Session.GetString("UserName");
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading statistics: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}