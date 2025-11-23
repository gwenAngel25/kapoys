// ============================================
// Models/User.cs
// ============================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = "";

        [Required]
        public UserRole Role { get; set; }

        [StringLength(50)]
        public string? EmployeeNumber { get; set; }

        [StringLength(50)]
        public string? StudentNumber { get; set; }

        public int? DepartmentId { get; set; }

        public int? BlockId { get; set; }

        [Range(1, 4)]
        public int? YearLevel { get; set; }

        [StringLength(255)]
        public string? QRCode { get; set; }

        [StringLength(255)]
        public string? RFIDTag { get; set; }

        public string? BiometricData { get; set; }

        [StringLength(255)]
        public string? Photo { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        public bool IsApproved { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        [ForeignKey("BlockId")]
        public Block? Block { get; set; }

        public ICollection<Attendance>? Attendances { get; set; }
        public ICollection<Attendance>? RecordedAttendances { get; set; }
        public ICollection<AttendanceLog>? PerformedLogs { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
        public ICollection<QRCodeRecord>? QRCodes { get; set; }
        public ICollection<Report>? GeneratedReports { get; set; }
    }

    public enum UserRole
    {
        Admin,
        Teacher,
        Student
    }
}