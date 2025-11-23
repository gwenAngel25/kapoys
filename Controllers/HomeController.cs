using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;

namespace AttendanceSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Admin/Teacher Dashboard
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Teacher")
                return RedirectToAction("Index", "Login");

            var attendanceList = _context.Attendances
                .Include(a => a.User)
                .Include(a => a.Subject)
                .OrderByDescending(a => a.Date)
                .ToList();

            ViewBag.Username = HttpContext.Session.GetString("UserName");
            return View(attendanceList);
        }

        public IActionResult PendingUsers()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Login");

            var pendingAdmins = _context.Users
                .Where(u => u.Role == UserRole.Admin && !u.IsApproved)
                .ToList();

            var pendingTeachers = _context.Users
                .Include(u => u.Department)
                .Where(u => u.Role == UserRole.Teacher && !u.IsApproved)
                .ToList();

            var pendingStudents = _context.Users
                .Include(u => u.Department)
                .Include(u => u.Block)
                .Where(u => u.Role == UserRole.Student && !u.IsApproved)
                .ToList();

            ViewBag.PendingAdmins = pendingAdmins;
            ViewBag.PendingTeachers = pendingTeachers;
            ViewBag.PendingStudents = pendingStudents;
            ViewBag.Username = HttpContext.Session.GetString("UserName");
            return View();
        }

        // Student Dashboard
        public IActionResult StudentDashboard()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Student")
                return RedirectToAction("Index", "Login");

            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Index", "Login");

            var attendanceList = _context.Attendances
                .Include(a => a.Subject)
                .Include(a => a.User)
                .Where(a => a.UserId == int.Parse(userId))
                .OrderByDescending(a => a.Date)
                .ToList();

            ViewBag.StudentName = HttpContext.Session.GetString("UserName");
            return View(attendanceList);
        }

        [HttpPost]
        public IActionResult ApproveAdmin(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Login");

            var user = _context.Users.Find(id);
            if (user != null && user.Role == UserRole.Admin)
            {
                user.IsApproved = true;
                _context.SaveChanges();
                TempData["Success"] = "Admin approved successfully!";
            }
            return RedirectToAction("PendingUsers");
        }

        [HttpPost]
        public IActionResult ApproveTeacher(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Login");

            var user = _context.Users.Find(id);
            if (user != null && user.Role == UserRole.Teacher)
            {
                user.IsApproved = true;
                _context.SaveChanges();
                TempData["Success"] = "Teacher approved successfully!";
            }
            return RedirectToAction("PendingUsers");
        }

        [HttpPost]
        public IActionResult ApproveStudent(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Login");

            var user = _context.Users.Find(id);
            if (user != null && user.Role == UserRole.Student)
            {
                user.IsApproved = true;
                _context.SaveChanges();
                TempData["Success"] = "Student approved successfully!";
            }
            return RedirectToAction("PendingUsers");
        }

        [HttpPost]
        public IActionResult RejectAdmin(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Login");

            var user = _context.Users
                .FirstOrDefault(u => u.Id == id && u.Role == UserRole.Admin && !u.IsApproved);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = "Admin registration rejected and removed.";
            }
            return RedirectToAction("PendingUsers");
        }

        [HttpPost]
        public IActionResult RejectTeacher(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Login");

            var user = _context.Users
                .FirstOrDefault(u => u.Id == id && u.Role == UserRole.Teacher && !u.IsApproved);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = "Teacher registration rejected and removed.";
            }
            return RedirectToAction("PendingUsers");
        }

        [HttpPost]
        public IActionResult RejectStudent(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Index", "Login");

            var user = _context.Users
                .FirstOrDefault(u => u.Id == id && u.Role == UserRole.Student && !u.IsApproved);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = "Student registration rejected and removed.";
            }
            return RedirectToAction("PendingUsers");
        }

        // Add Attendance (GET)
        [HttpGet]
        public IActionResult AddAttendance()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Teacher")
                return RedirectToAction("Index", "Login");

            ViewBag.Students = _context.Users
                .Where(u => u.Role == UserRole.Student && u.IsApproved)
                .OrderBy(u => u.Name)
                .ToList();

            ViewBag.Subjects = _context.Subjects.ToList();
            return View();
        }

        // Add Attendance (POST)
        [HttpPost]
        public IActionResult AddAttendance(Attendance model)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Teacher")
                return RedirectToAction("Index", "Login");

            if (ModelState.IsValid)
            {
                model.Date = DateTime.Now.Date;
                model.TimeIn = DateTime.Now.TimeOfDay;
                model.CheckInMethod = CheckInMethod.Manual;

                // Get current user ID
                var currentUserId = HttpContext.Session.GetString("UserId");
                if (!string.IsNullOrEmpty(currentUserId))
                {
                    model.RecordedByUserId = int.Parse(currentUserId);
                }

                // Calculate total hours if time out exists
                if (model.TimeOut.HasValue)
                {
                    model.TotalHours = (decimal)(model.TimeOut.Value - model.TimeIn).TotalHours;
                }

                _context.Attendances.Add(model);
                _context.SaveChanges();

                TempData["Success"] = "Attendance successfully recorded!";
                return RedirectToAction("Dashboard");
            }

            ViewBag.Students = _context.Users
                .Where(u => u.Role == UserRole.Student && u.IsApproved)
                .OrderBy(u => u.Name)
                .ToList();
            ViewBag.Subjects = _context.Subjects.ToList();
            return View(model);
        }

        // Edit Attendance (GET)
        [HttpGet]
        public IActionResult EditAttendance(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Teacher")
                return RedirectToAction("Index", "Login");

            var attendance = _context.Attendances.Find(id);
            if (attendance == null) return NotFound();

            ViewBag.Students = _context.Users
                .Where(u => u.Role == UserRole.Student && u.IsApproved)
                .OrderBy(u => u.Name)
                .ToList();
            ViewBag.Subjects = _context.Subjects.ToList();

            return View(attendance);
        }

        // Edit Attendance (POST)
        [HttpPost]
        public IActionResult EditAttendance(Attendance model)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Teacher")
                return RedirectToAction("Index", "Login");

            if (ModelState.IsValid)
            {
                // Validation: Ensure Time Out is after Time In
                if (model.TimeOut.HasValue && model.TimeOut.Value <= model.TimeIn)
                {
                    ModelState.AddModelError("TimeOut", "Time Out must be after Time In.");

                    ViewBag.Students = _context.Users
                        .Where(u => u.Role == UserRole.Student && u.IsApproved)
                        .OrderBy(u => u.Name)
                        .ToList();
                    ViewBag.Subjects = _context.Subjects.ToList();
                    return View(model);
                }

                var attendance = _context.Attendances.Find(model.Id);
                if (attendance == null) return NotFound();

                attendance.UserId = model.UserId;
                attendance.SubjectId = model.SubjectId;
                attendance.Date = model.Date;
                attendance.TimeIn = model.TimeIn;
                attendance.TimeOut = model.TimeOut;
                attendance.Status = model.Status;
                attendance.Remarks = model.Remarks;
                attendance.IsEdited = true;

                // Get current user ID
                var currentUserId = HttpContext.Session.GetString("UserId");
                if (!string.IsNullOrEmpty(currentUserId))
                {
                    attendance.EditedByUserId = int.Parse(currentUserId);
                    attendance.EditedAt = DateTime.Now;
                }

                // Calculate total hours if time out exists
                if (attendance.TimeOut.HasValue)
                {
                    attendance.TotalHours = (decimal)(attendance.TimeOut.Value - attendance.TimeIn).TotalHours;
                }

                _context.SaveChanges();

                TempData["Success"] = "Attendance updated successfully!";
                return RedirectToAction("Dashboard");
            }

            ViewBag.Students = _context.Users
                .Where(u => u.Role == UserRole.Student && u.IsApproved)
                .OrderBy(u => u.Name)
                .ToList();
            ViewBag.Subjects = _context.Subjects.ToList();
            return View(model);
        }

        // Delete Attendance
        [HttpPost]
        public IActionResult DeleteAttendance(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Teacher")
                return RedirectToAction("Index", "Login");

            var attendance = _context.Attendances.Find(id);
            if (attendance == null) return NotFound();

            _context.Attendances.Remove(attendance);
            _context.SaveChanges();

            TempData["Success"] = "Attendance deleted successfully!";
            return RedirectToAction("Dashboard");
        }

        // Check Out (Student self-service)
        [HttpPost]
        public IActionResult CheckOut(int attendanceId)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Student")
                return RedirectToAction("Index", "Login");

            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Index", "Login");

            var attendance = _context.Attendances
                .Include(a => a.User)
                .FirstOrDefault(a => a.Id == attendanceId && a.UserId == int.Parse(userId));

            if (attendance == null || attendance.TimeOut.HasValue)
                return NotFound();

            attendance.TimeOut = DateTime.Now.TimeOfDay;
            attendance.CheckOutMethod = CheckInMethod.Self;

            // Calculate total hours
            attendance.TotalHours = (decimal)(attendance.TimeOut.Value - attendance.TimeIn).TotalHours;

            _context.SaveChanges();

            TempData["Success"] = "Checked out successfully!";
            return RedirectToAction("StudentDashboard");
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}