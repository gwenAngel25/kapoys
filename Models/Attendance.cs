// ============================================
// Models/Attendance.cs
// ============================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        public int? SubjectId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public TimeSpan TimeIn { get; set; }

        public TimeSpan? TimeOut { get; set; }

        [Required]
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

        public CheckInMethod CheckInMethod { get; set; } = CheckInMethod.Manual;

        public CheckInMethod? CheckOutMethod { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? TotalHours { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal OvertimeHours { get; set; } = 0;

        public string? Remarks { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        public int? RecordedByUserId { get; set; }

        public bool IsEdited { get; set; } = false;

        public int? EditedByUserId { get; set; }

        public DateTime? EditedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [ForeignKey("SubjectId")]
        public Subject? Subject { get; set; }

        [ForeignKey("RecordedByUserId")]
        public User? RecordedBy { get; set; }

        [ForeignKey("EditedByUserId")]
        public User? EditedBy { get; set; }

        public ICollection<AttendanceLog>? Logs { get; set; }

        // Computed property
        [NotMapped]
        public decimal? Duration => TimeOut.HasValue
            ? (decimal)(TimeOut.Value - TimeIn).TotalHours
            : null;
    }

    public enum AttendanceStatus
    {
        Present,
        Late,
        Absent,
        Excused,
        HalfDay
    }

    public enum CheckInMethod
    {
        Manual,
        QR,
        RFID,
        Biometric,
        Self
    }
}