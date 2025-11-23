// ============================================
// Models/QRCodeRecord.cs
// ============================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models
{
    public class QRCodeRecord
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(255)]
        public string QRCodeString { get; set; } = "";

        [StringLength(255)]
        public string? QRImagePath { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime GeneratedAt { get; set; } = DateTime.Now;

        public DateTime? ExpiresAt { get; set; }

        public DateTime? LastUsedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}
