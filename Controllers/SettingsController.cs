// ============================================
// SettingsController.cs
// ============================================
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    public class SettingsController : Controller
    {
        private readonly AppDbContext _context;

        public SettingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Settings
        public async Task<IActionResult> Index()
        {
            var settings = await _context.Settings
                .OrderBy(s => s.SettingKey)
                .ToListAsync();
            return View(settings);
        }

        // GET: Settings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var setting = await _context.Settings.FindAsync(id);
            if (setting == null) return NotFound();

            return View(setting);
        }

        // POST: Settings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Setting setting)
        {
            if (id != setting.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var userId = HttpContext.Session.GetString("UserId");
                    setting.UpdatedByUserId = int.Parse(userId ?? "1");
                    setting.UpdatedAt = DateTime.Now;
                    _context.Update(setting);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Setting updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SettingExists(setting.Id))
                        return NotFound();
                    throw;
                }
            }
            return View(setting);
        }

        private bool SettingExists(int id)
        {
            return _context.Settings.Any(e => e.Id == id);
        }
    }
}
