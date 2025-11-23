using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly AppDbContext _context;

        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }

        // Check if user is logged in
        private bool CheckSession()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return false;
            }
            return true;
        }

        // GET: Departments
        public async Task<IActionResult> Index()
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var departments = await _context.Departments
                    .Include(d => d.Head)
                    .OrderBy(d => d.Name)
                    .ToListAsync();
                return View(departments);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading departments: {ex.Message}";
                return View(new List<Department>());
            }
        }

        // GET: Departments/Create
        public IActionResult Create()
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                // Load full User objects instead of anonymous type
                var teachers = _context.Users
                    .Where(u => u.Role == UserRole.Teacher && u.IsActive)
                    .ToList();

                ViewBag.Teachers = new SelectList(teachers, "Id", "Name");
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading form: {ex.Message}";
                ViewBag.Teachers = new SelectList(new List<User>(), "Id", "Name");
                return View();
            }
        }

        // POST: Departments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                // Remove ModelState errors for navigation properties
                ModelState.Remove("Head");
                ModelState.Remove("Users");
                ModelState.Remove("Blocks");
                ModelState.Remove("Subjects");

                if (ModelState.IsValid)
                {
                    department.CreatedAt = DateTime.Now;
                    department.UpdatedAt = DateTime.Now;
                    _context.Departments.Add(department);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Department created successfully!";
                    return RedirectToAction(nameof(Index));
                }

                // If we got here, something failed, redisplay form
                var teachers = _context.Users
                    .Where(u => u.Role == UserRole.Teacher && u.IsActive)
                    .ToList();
                ViewBag.Teachers = new SelectList(teachers, "Id", "Name", department.HeadUserId);
                return View(department);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating department: {ex.Message}";
                var teachers = _context.Users
                    .Where(u => u.Role == UserRole.Teacher && u.IsActive)
                    .ToList();
                ViewBag.Teachers = new SelectList(teachers, "Id", "Name", department.HeadUserId);
                return View(department);
            }
        }

        // GET: Departments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            if (id == null)
            {
                TempData["Error"] = "Department ID is required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department == null)
                {
                    TempData["Error"] = "Department not found.";
                    return RedirectToAction(nameof(Index));
                }

                var teachers = _context.Users
                    .Where(u => u.Role == UserRole.Teacher && u.IsActive)
                    .ToList();
                ViewBag.Teachers = new SelectList(teachers, "Id", "Name", department.HeadUserId);
                return View(department);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading department: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Departments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Department department)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            if (id != department.Id)
            {
                TempData["Error"] = "Department ID mismatch.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Remove ModelState errors for navigation properties
                ModelState.Remove("Head");
                ModelState.Remove("Users");
                ModelState.Remove("Blocks");
                ModelState.Remove("Subjects");

                if (ModelState.IsValid)
                {
                    department.UpdatedAt = DateTime.Now;
                    _context.Update(department);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Department updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                var teachers = _context.Users
                    .Where(u => u.Role == UserRole.Teacher && u.IsActive)
                    .ToList();
                ViewBag.Teachers = new SelectList(teachers, "Id", "Name", department.HeadUserId);
                return View(department);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartmentExists(department.Id))
                {
                    TempData["Error"] = "Department no longer exists.";
                    return RedirectToAction(nameof(Index));
                }
                throw;
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating department: {ex.Message}";
                var teachers = _context.Users
                    .Where(u => u.Role == UserRole.Teacher && u.IsActive)
                    .ToList();
                ViewBag.Teachers = new SelectList(teachers, "Id", "Name", department.HeadUserId);
                return View(department);
            }
        }

        // GET: Departments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            if (id == null)
            {
                TempData["Error"] = "Department ID is required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var department = await _context.Departments
                    .Include(d => d.Head)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (department == null)
                {
                    TempData["Error"] = "Department not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(department);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading department: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Departments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!CheckSession())
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department != null)
                {
                    _context.Departments.Remove(department);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Department deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Department not found.";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting department: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool DepartmentExists(int id)
        {
            return _context.Departments.Any(e => e.Id == id);
        }
    }
}