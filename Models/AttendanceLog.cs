// ============================================
// Models/AttendanceLog.cs
// ============================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models
{
    public class AttendanceLog
    {
        public int Id { get; set; }

        [Required]
        public int AttendanceId { get; set; }

        [Required]
        public LogAction Action { get; set; }

        [Required]
        public int PerformedByUserId { get; set; }

        public string? OldValues { get; set; } // JSON

        public string? NewValues { get; set; } // JSON

        [StringLength(45)]
        public string? IpAddress { get; set; }

        [StringLength(255)]
        public string? UserAgent { get; set; }

        public string? Reason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("AttendanceId")]
        public Attendance? Attendance { get; set; }

        [ForeignKey("PerformedByUserId")]
        public User? PerformedBy { get; set; }
    }

    public enum LogAction
    {
        Create,
        Update,
        Delete,
        Approve,
        Reject
    }
}
