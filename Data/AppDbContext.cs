// ============================================
// Data/AppDbContext.cs
// ============================================
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Models;

namespace AttendanceSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Block> Blocks { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<AttendanceLog> AttendanceLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<QRCodeRecord> QRCodes { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<PasswordReset> PasswordResets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================
            // CONFIGURE RELATIONSHIPS
            // ============================================

            // User relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Block)
                .WithMany(b => b.Students)
                .HasForeignKey(u => u.BlockId)
                .OnDelete(DeleteBehavior.SetNull);

            // Department relationships
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Head)
                .WithMany()
                .HasForeignKey(d => d.HeadUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Block relationships
            modelBuilder.Entity<Block>()
                .HasOne(b => b.Department)
                .WithMany(d => d.Blocks)
                .HasForeignKey(b => b.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Block>()
                .HasOne(b => b.Adviser)
                .WithMany()
                .HasForeignKey(b => b.AdviserUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Subject relationships
            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Subjects)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Teacher)
                .WithMany()
                .HasForeignKey(s => s.TeacherUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Attendance relationships
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.User)
                .WithMany(u => u.Attendances)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Subject)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.RecordedBy)
                .WithMany(u => u.RecordedAttendances)
                .HasForeignKey(a => a.RecordedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.EditedBy)
                .WithMany()
                .HasForeignKey(a => a.EditedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // AttendanceLog relationships
            modelBuilder.Entity<AttendanceLog>()
                .HasOne(al => al.Attendance)
                .WithMany(a => a.Logs)
                .HasForeignKey(al => al.AttendanceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AttendanceLog>()
                .HasOne(al => al.PerformedBy)
                .WithMany(u => u.PerformedLogs)
                .HasForeignKey(al => al.PerformedByUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Notification relationships
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // QRCode relationships
            modelBuilder.Entity<QRCodeRecord>()
                .HasOne(qr => qr.User)
                .WithMany(u => u.QRCodes)
                .HasForeignKey(qr => qr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report relationships
            modelBuilder.Entity<Report>()
                .HasOne(r => r.GeneratedBy)
                .WithMany(u => u.GeneratedReports)
                .HasForeignKey(r => r.GeneratedByUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Setting relationships
            modelBuilder.Entity<Setting>()
                .HasOne(s => s.UpdatedBy)
                .WithMany()
                .HasForeignKey(s => s.UpdatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // PasswordReset relationships
            modelBuilder.Entity<PasswordReset>()
                .HasOne(pr => pr.User)
                .WithMany()
                .HasForeignKey(pr => pr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================
            // CONFIGURE INDEXES
            // ============================================

            // User indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.StudentNumber)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.EmployeeNumber)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Role);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.IsApproved);

            // Department indexes
            modelBuilder.Entity<Department>()
                .HasIndex(d => d.Code)
                .IsUnique();

            // Block indexes
            modelBuilder.Entity<Block>()
                .HasIndex(b => new { b.BlockNumber, b.YearLevel, b.DepartmentId })
                .IsUnique();

            // Subject indexes
            modelBuilder.Entity<Subject>()
                .HasIndex(s => s.SubjectCode)
                .IsUnique();

            // Attendance indexes
            modelBuilder.Entity<Attendance>()
                .HasIndex(a => a.Date);

            modelBuilder.Entity<Attendance>()
                .HasIndex(a => new { a.UserId, a.Date });

            modelBuilder.Entity<Attendance>()
                .HasIndex(a => a.Status);

            // QRCode indexes
            modelBuilder.Entity<QRCodeRecord>()
                .HasIndex(qr => qr.QRCodeString)
                .IsUnique();

            // Setting indexes
            modelBuilder.Entity<Setting>()
                .HasIndex(s => s.SettingKey)
                .IsUnique();

            // PasswordReset indexes
            modelBuilder.Entity<PasswordReset>()
                .HasIndex(pr => pr.ResetToken);

            modelBuilder.Entity<PasswordReset>()
                .HasIndex(pr => new { pr.UserId, pr.CreatedAt });

            // ============================================
            // CONFIGURE ENUMS AS STRINGS
            // ============================================

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Attendance>()
                .Property(a => a.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Attendance>()
                .Property(a => a.CheckInMethod)
                .HasConversion<string>();

            modelBuilder.Entity<Attendance>()
                .Property(a => a.CheckOutMethod)
                .HasConversion<string>();

            modelBuilder.Entity<AttendanceLog>()
                .Property(al => al.Action)
                .HasConversion<string>();

            modelBuilder.Entity<Notification>()
                .Property(n => n.Type)
                .HasConversion<string>();

            modelBuilder.Entity<Notification>()
                .Property(n => n.SentVia)
                .HasConversion<string>();

            modelBuilder.Entity<Report>()
                .Property(r => r.ReportType)
                .HasConversion<string>();

            modelBuilder.Entity<Report>()
                .Property(r => r.ReportFormat)
                .HasConversion<string>();

            // ============================================
            // SEED DATA
            // ============================================

            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department
                {
                    Id = 1,
                    Name = "College of Information Technology",
                    Code = "CIT",
                    Description = "Information Technology and Computer Science programs",
                    CreatedAt = DateTime.Now
                },
                new Department
                {
                    Id = 2,
                    Name = "College of Engineering",
                    Code = "COE",
                    Description = "Engineering programs",
                    CreatedAt = DateTime.Now
                },
                new Department
                {
                    Id = 3,
                    Name = "College of Business Administration",
                    Code = "CBA",
                    Description = "Business and management programs",
                    CreatedAt = DateTime.Now
                },
                new Department
                {
                    Id = 4,
                    Name = "College of Arts and Sciences",
                    Code = "CAS",
                    Description = "Liberal arts and sciences programs",
                    CreatedAt = DateTime.Now
                }
            );

            // Seed Blocks
            modelBuilder.Entity<Block>().HasData(
                new Block { Id = 1, BlockNumber = "A", YearLevel = 4, DepartmentId = 1, RoomNumber = "Room 401", CreatedAt = DateTime.Now },
                new Block { Id = 2, BlockNumber = "B", YearLevel = 4, DepartmentId = 1, RoomNumber = "Room 402", CreatedAt = DateTime.Now },
                new Block { Id = 3, BlockNumber = "C", YearLevel = 4, DepartmentId = 1, RoomNumber = "Room 403", CreatedAt = DateTime.Now },
                new Block { Id = 4, BlockNumber = "A", YearLevel = 3, DepartmentId = 1, RoomNumber = "Room 301", CreatedAt = DateTime.Now },
                new Block { Id = 5, BlockNumber = "B", YearLevel = 3, DepartmentId = 1, RoomNumber = "Room 302", CreatedAt = DateTime.Now },
                new Block { Id = 6, BlockNumber = "A", YearLevel = 2, DepartmentId = 1, RoomNumber = "Room 201", CreatedAt = DateTime.Now },
                new Block { Id = 7, BlockNumber = "B", YearLevel = 2, DepartmentId = 1, RoomNumber = "Room 202", CreatedAt = DateTime.Now },
                new Block { Id = 8, BlockNumber = "A", YearLevel = 1, DepartmentId = 1, RoomNumber = "Room 101", CreatedAt = DateTime.Now },
                new Block { Id = 9, BlockNumber = "B", YearLevel = 1, DepartmentId = 1, RoomNumber = "Room 102", CreatedAt = DateTime.Now }
            );

            // Seed Default Admin
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "System Administrator",
                    Email = "admin@school.edu",
                    Password = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRole.Admin,
                    IsApproved = true,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );

            // Seed Subjects (IT - Year 4)
            modelBuilder.Entity<Subject>().HasData(
                new Subject
                {
                    Id = 1,
                    SubjectName = "IT315 - Web Information System",
                    SubjectCode = "IT315",
                    DepartmentId = 1,
                    ScheduleTime = new TimeSpan(8, 0, 0),
                    ScheduleDays = "Monday,Wednesday",
                    CreatedAt = DateTime.Now
                },
                new Subject
                {
                    Id = 2,
                    SubjectName = "IT316 - ICT Trends",
                    SubjectCode = "IT316",
                    DepartmentId = 1,
                    ScheduleTime = new TimeSpan(10, 0, 0),
                    ScheduleDays = "Tuesday,Thursday",
                    CreatedAt = DateTime.Now
                },
                new Subject
                {
                    Id = 3,
                    SubjectName = "IT317 - C#.Net Programming",
                    SubjectCode = "IT317",
                    DepartmentId = 1,
                    ScheduleTime = new TimeSpan(13, 0, 0),
                    ScheduleDays = "Monday,Wednesday",
                    CreatedAt = DateTime.Now
                },
                new Subject
                {
                    Id = 4,
                    SubjectName = "IT318 - VB.Net Programming",
                    SubjectCode = "IT318",
                    DepartmentId = 1,
                    ScheduleTime = new TimeSpan(15, 0, 0),
                    ScheduleDays = "Tuesday,Thursday",
                    CreatedAt = DateTime.Now
                },
                new Subject
                {
                    Id = 5,
                    SubjectName = "IT319 - Project Management for IT",
                    SubjectCode = "IT319",
                    DepartmentId = 1,
                    ScheduleTime = new TimeSpan(8, 0, 0),
                    ScheduleDays = "Friday",
                    CreatedAt = DateTime.Now
                },
                new Subject
                {
                    Id = 6,
                    SubjectName = "IT Elect 1 - IT Elective 1",
                    SubjectCode = "ITELECT1",
                    DepartmentId = 1,
                    ScheduleTime = new TimeSpan(10, 0, 0),
                    ScheduleDays = "Friday",
                    CreatedAt = DateTime.Now
                },
                new Subject
                {
                    Id = 7,
                    SubjectName = "Phys 1 - Advanced Physics",
                    SubjectCode = "PHYS1",
                    DepartmentId = 1,
                    ScheduleTime = new TimeSpan(13, 0, 0),
                    ScheduleDays = "Friday",
                    CreatedAt = DateTime.Now
                }
            );

            // Seed Settings
            modelBuilder.Entity<Setting>().HasData(
                new Setting
                {
                    Id = 1,
                    SettingKey = "late_threshold_minutes",
                    SettingValue = "15",
                    Description = "Minutes after scheduled time to mark as late",
                    UpdatedAt = DateTime.Now
                },
                new Setting
                {
                    Id = 2,
                    SettingKey = "work_hours_per_day",
                    SettingValue = "8",
                    Description = "Standard work/study hours per day",
                    UpdatedAt = DateTime.Now
                },
                new Setting
                {
                    Id = 3,
                    SettingKey = "overtime_threshold",
                    SettingValue = "8",
                    Description = "Hours after which overtime starts",
                    UpdatedAt = DateTime.Now
                },
                new Setting
                {
                    Id = 4,
                    SettingKey = "auto_absent_enabled",
                    SettingValue = "true",
                    Description = "Automatically mark as absent if no check-in",
                    UpdatedAt = DateTime.Now
                },
                new Setting
                {
                    Id = 5,
                    SettingKey = "notification_enabled",
                    SettingValue = "true",
                    Description = "Enable email/SMS notifications",
                    UpdatedAt = DateTime.Now
                },
                new Setting
                {
                    Id = 6,
                    SettingKey = "qr_code_expiry_days",
                    SettingValue = "365",
                    Description = "QR code validity period in days",
                    UpdatedAt = DateTime.Now
                },
                new Setting
                {
                    Id = 7,
                    SettingKey = "session_timeout_minutes",
                    SettingValue = "30",
                    Description = "Session timeout in minutes",
                    UpdatedAt = DateTime.Now
                },
                new Setting
                {
                    Id = 8,
                    SettingKey = "allow_self_checkout",
                    SettingValue = "true",
                    Description = "Allow students to check out themselves",
                    UpdatedAt = DateTime.Now
                }
            );
        }
    }
}