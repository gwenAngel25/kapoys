// ============================================
// ReportsController.cs
// ============================================
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Reports
        public IActionResult Index()
        {
            return View();
        }

        // POST: Daily Report
        [HttpPost]
        public async Task<IActionResult> DailyReport(DateTime date)
        {
            var attendance = await _context.Attendances
                .Include(a => a.User)
                .Include(a => a.Subject)
                .Where(a => a.Date.Date == date.Date)
                .OrderBy(a => a.User.Name)
                .ToListAsync();

            ViewBag.ReportDate = date;
            ViewBag.ReportType = "Daily";
            return View("ReportView", attendance);
        }

        // POST: Weekly Report
        [HttpPost]
        public async Task<IActionResult> WeeklyReport()
        {
            var today = DateTime.Today;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(6);

            var attendance = await _context.Attendances
                .Include(a => a.User)
                .Include(a => a.Subject)
                .Where(a => a.Date >= startOfWeek && a.Date <= endOfWeek)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.User.Name)
                .ToListAsync();

            ViewBag.DateFrom = startOfWeek;
            ViewBag.DateTo = endOfWeek;
            ViewBag.ReportType = "Weekly";
            return View("ReportView", attendance);
        }

        // POST: Monthly Report
        [HttpPost]
        public async Task<IActionResult> MonthlyReport(string month)
        {
            var date = DateTime.Parse(month + "-01");
            var startOfMonth = new DateTime(date.Year, date.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            var attendance = await _context.Attendances
                .Include(a => a.User)
                .Include(a => a.Subject)
                .Where(a => a.Date >= startOfMonth && a.Date <= endOfMonth)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.User.Name)
                .ToListAsync();

            ViewBag.DateFrom = startOfMonth;
            ViewBag.DateTo = endOfMonth;
            ViewBag.ReportType = "Monthly";
            return View("ReportView", attendance);
        }

        // POST: Custom Report
        [HttpPost]
        public async Task<IActionResult> CustomReport(DateTime dateFrom, DateTime dateTo)
        {
            var attendance = await _context.Attendances
                .Include(a => a.User)
                .Include(a => a.Subject)
                .Where(a => a.Date >= dateFrom && a.Date <= dateTo)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.User.Name)
                .ToListAsync();

            ViewBag.DateFrom = dateFrom;
            ViewBag.DateTo = dateTo;
            ViewBag.ReportType = "Custom";
            return View("ReportView", attendance);
        }
    }
}