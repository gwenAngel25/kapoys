// ============================================
// Controllers/LoginController.cs
// ============================================
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public IActionResult Index() => View();

        // POST: Login
        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please fill in all fields!";
                return View();
            }

            // Search by email, student number, or employee number
            var user = _context.Users
                .Include(u => u.Department)
                .Include(u => u.Block)
                .FirstOrDefault(u =>
                    u.Email == username ||
                    u.StudentNumber == username ||
                    u.EmployeeNumber == username);

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                if (!user.IsApproved)
                {
                    ViewBag.Error = "Your account is pending admin approval.";
                    return View();
                }

                if (!user.IsActive)
                {
                    ViewBag.Error = "Your account has been deactivated. Please contact administration.";
                    return View();
                }

                // Set session
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("Role", user.Role.ToString());
                HttpContext.Session.SetString("UserName", user.Name);
                HttpContext.Session.SetString("Email", user.Email);

                if (user.Role == UserRole.Student)
                {
                    HttpContext.Session.SetString("StudentNumber", user.StudentNumber ?? "");
                    HttpContext.Session.SetInt32("YearLevel", user.YearLevel ?? 0);

                    if (user.Block != null)
                    {
                        HttpContext.Session.SetString("BlockNumber", user.Block.BlockNumber);
                    }
                }

                // Redirect based on role
                if (user.Role == UserRole.Admin || user.Role == UserRole.Teacher)
                {
                    return RedirectToAction("Dashboard", "Home");
                }
                else
                {
                    return RedirectToAction("StudentDashboard", "Home");
                }
            }

            ViewBag.Error = "Invalid username/email or password!";
            return View();
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}