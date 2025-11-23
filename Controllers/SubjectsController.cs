using AttendanceSystem.Data;
using AttendanceSystem.Models;
using AttendanceSystem.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    [SessionCheck]
    public class SubjectsController : Controller
    {
        private readonly AppDbContext _context;

        public SubjectsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Subjects
        public async Task<IActionResult> Index()
        {
            var subjects = await _context.Subjects
                .Include(s => s.Department)
                .Include(s => s.Teacher)
                .OrderBy(s => s.SubjectCode)
                .ToListAsync();
            return View(subjects);
        }

        // GET: Subjects/Create
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            ViewBag.Teachers = new SelectList(
                _context.Users.Where(u => u.Role == UserRole.Teacher && u.IsActive),
                "Id", "Name");
            return View();
        }

        // POST: Subjects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject subject)
        {
            if (ModelState.IsValid)
            {
                subject.CreatedAt = DateTime.Now;
                subject.UpdatedAt = DateTime.Now;
                _context.Subjects.Add(subject);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Subject created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", subject.DepartmentId);
            ViewBag.Teachers = new SelectList(
                _context.Users.Where(u => u.Role == UserRole.Teacher && u.IsActive),
                "Id", "Name", subject.TeacherUserId);
            return View(subject);
        }

        // GET: Subjects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return NotFound();

            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", subject.DepartmentId);
            ViewBag.Teachers = new SelectList(
                _context.Users.Where(u => u.Role == UserRole.Teacher && u.IsActive),
                "Id", "Name", subject.TeacherUserId);
            return View(subject);
        }

        // POST: Subjects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Subject subject)
        {
            if (id != subject.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    subject.UpdatedAt = DateTime.Now;
                    _context.Update(subject);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Subject updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubjectExists(subject.Id))
                        return NotFound();
                    throw;
                }
            }
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", subject.DepartmentId);
            ViewBag.Teachers = new SelectList(
                _context.Users.Where(u => u.Role == UserRole.Teacher && u.IsActive),
                "Id", "Name", subject.TeacherUserId);
            return View(subject);
        }

        // GET: Subjects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var subject = await _context.Subjects
                .Include(s => s.Department)
                .Include(s => s.Teacher)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (subject == null) return NotFound();

            return View(subject);
        }

        // POST: Subjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Subject deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool SubjectExists(int id)
        {
            return _context.Subjects.Any(e => e.Id == id);
        }
    }
}