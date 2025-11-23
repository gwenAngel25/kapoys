// ============================================
// Models/Department.cs
// ============================================
using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string Code { get; set; } = "";

        public string? Description { get; set; }

        public int? HeadUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public User? Head { get; set; }
        public ICollection<User>? Users { get; set; }
        public ICollection<Block>? Blocks { get; set; }
        public ICollection<Subject>? Subjects { get; set; }
    }
}
