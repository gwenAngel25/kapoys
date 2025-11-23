// ============================================
// Models/Subject.cs
// ============================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string SubjectCode { get; set; } = "";

        public int? DepartmentId { get; set; }

        public int? TeacherUserId { get; set; }

        public TimeSpan? ScheduleTime { get; set; }

        [StringLength(50)]
        public string? ScheduleDays { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        [ForeignKey("TeacherUserId")]
        public User? Teacher { get; set; }

        public ICollection<Attendance>? Attendances { get; set; }
    }
}
