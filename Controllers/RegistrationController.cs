// ============================================
// Controllers/RegistrationController.cs
// ============================================
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AttendanceSystem.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly AppDbContext _context;

        public RegistrationController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Registration
        public IActionResult Index()
        {
            // Populate dropdowns
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            ViewBag.Blocks = new SelectList(_context.Blocks.OrderBy(b => b.YearLevel).ThenBy(b => b.BlockNumber), "Id", "BlockNumber");
            ViewBag.YearLevels = new SelectList(new[] { 1, 2, 3, 4 });

            return View();
        }

        // POST: Registration
        [HttpPost]
        public IActionResult Index(
            string role,
            // Teacher fields
            string? teacherName,
            string? employeeNumber,
            string? teacherEmail,
            string? teacherPassword,
            int? teacherDepartmentId,
            // Student fields
            string? studentName,
            string? studentNumber,
            string? studentEmail,
            string? studentPassword,
            int? studentDepartmentId,
            int? blockId,
            int? yearLevel)
        {
            if (string.IsNullOrEmpty(role))
            {
                ViewBag.Message = "Please select a valid role.";
                ViewBag.MessageType = "danger";
                RepopulateDropdowns();
                return View();
            }

            if (role == "Teacher")
            {
                // Validate teacher fields
                if (string.IsNullOrEmpty(teacherName) || string.IsNullOrEmpty(employeeNumber) ||
                    string.IsNullOrEmpty(teacherEmail) || string.IsNullOrEmpty(teacherPassword))
                {
                    ViewBag.Message = "All teacher fields are required!";
                    ViewBag.MessageType = "danger";
                    RepopulateDropdowns();
                    return View();
                }

                // Check for duplicate employee number
                if (_context.Users.Any(u => u.EmployeeNumber == employeeNumber))
                {
                    ViewBag.Message = "Employee number already exists!";
                    ViewBag.MessageType = "danger";
                    RepopulateDropdowns();
                    return View();
                }

                // Check for duplicate email
                if (_context.Users.Any(u => u.Email == teacherEmail))
                {
                    ViewBag.Message = "Email already exists!";
                    ViewBag.MessageType = "danger";
                    RepopulateDropdowns();
                    return View();
                }

                try
                {
                    // Create teacher
                    var teacher = new User
                    {
                        Name = teacherName,
                        Email = teacherEmail,
                        Password = BCrypt.Net.BCrypt.HashPassword(teacherPassword),
                        Role = UserRole.Teacher,
                        EmployeeNumber = employeeNumber,
                        DepartmentId = teacherDepartmentId,
                        IsApproved = false,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    _context.Users.Add(teacher);
                    _context.SaveChanges();
                }
                catch
                {
                    ViewBag.Message = "Registration failed. This email or employee number may already exist.";
                    ViewBag.MessageType = "danger";
                    RepopulateDropdowns();
                    return View();
                }

                TempData["SuccessMessage"] = "Teacher registered successfully! Please wait for admin approval.";
                return RedirectToAction("RegistrationPending");
            }
            else if (role == "Student")
            {
                // Validate student fields
                if (string.IsNullOrEmpty(studentName) || string.IsNullOrEmpty(studentNumber) ||
                    string.IsNullOrEmpty(studentEmail) || string.IsNullOrEmpty(studentPassword) ||
                    !studentDepartmentId.HasValue || !blockId.HasValue || !yearLevel.HasValue)
                {
                    ViewBag.Message = "All student fields are required!";
                    ViewBag.MessageType = "danger";
                    RepopulateDropdowns();
                    return View();
                }

                // Check for duplicate student number
                if (_context.Users.Any(u => u.StudentNumber == studentNumber))
                {
                    ViewBag.Message = "Student number already exists!";
                    ViewBag.MessageType = "danger";
                    RepopulateDropdowns();
                    return View();
                }

                // Check for duplicate email
                if (_context.Users.Any(u => u.Email == studentEmail))
                {
                    ViewBag.Message = "Email already exists!";
                    ViewBag.MessageType = "danger";
                    RepopulateDropdowns();
                    return View();
                }

                try
                {
                    // Create student
                    var student = new User
                    {
                        Name = studentName,
                        Email = studentEmail,
                        Password = BCrypt.Net.BCrypt.HashPassword(studentPassword),
                        Role = UserRole.Student,
                        StudentNumber = studentNumber,
                        DepartmentId = studentDepartmentId,
                        BlockId = blockId,
                        YearLevel = yearLevel,
                        IsApproved = false,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    _context.Users.Add(student);
                    _context.SaveChanges();
                }
                catch
                {
                    ViewBag.Message = "Registration failed. This email or student number may already exist.";
                    ViewBag.MessageType = "danger";
                    RepopulateDropdowns();
                    return View();
                }

                TempData["SuccessMessage"] = "Student registered successfully! Please wait for admin approval.";
                return RedirectToAction("RegistrationPending");
            }

            ViewBag.Message = "Invalid role selection!";
            ViewBag.MessageType = "danger";
            RepopulateDropdowns();
            return View();
        }

        public IActionResult RegistrationPending()
        {
            return View();
        }

        private void RepopulateDropdowns()
        {
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            ViewBag.Blocks = new SelectList(_context.Blocks.OrderBy(b => b.YearLevel).ThenBy(b => b.BlockNumber), "Id", "BlockNumber");
            ViewBag.YearLevels = new SelectList(new[] { 1, 2, 3, 4 });
        }

        // API endpoint to get blocks by department and year level
        [HttpGet]
        public JsonResult GetBlocksByDepartmentAndYear(int departmentId, int yearLevel)
        {
            var blocks = _context.Blocks
                .Where(b => b.DepartmentId == departmentId && b.YearLevel == yearLevel)
                .Select(b => new { b.Id, DisplayName = $"Block {b.BlockNumber} - {b.RoomNumber}" })
                .ToList();

            return Json(blocks);
        }
    }
}