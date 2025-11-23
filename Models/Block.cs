// ============================================
// Models/Block.cs
// ============================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models
{
    public class Block
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string BlockNumber { get; set; } = "";

        [Required]
        [Range(1, 4)]
        public int YearLevel { get; set; }

        public int? DepartmentId { get; set; }

        public int? AdviserUserId { get; set; }

        [StringLength(50)]
        public string? RoomNumber { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        [ForeignKey("AdviserUserId")]
        public User? Adviser { get; set; }

        public ICollection<User>? Students { get; set; }
    }
}
