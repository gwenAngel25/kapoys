// ============================================
// Models/Report.cs
// ============================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models
{
    public class Report
    {
        public int Id { get; set; }

        [Required]
        public ReportType ReportType { get; set; }

        [Required]
        public ReportFormat ReportFormat { get; set; }

        [Required]
        public DateTime DateFrom { get; set; }

        [Required]
        public DateTime DateTo { get; set; }

        public string? Filters { get; set; } // JSON

        [StringLength(255)]
        public string? FilePath { get; set; }

        [Required]
        public int GeneratedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("GeneratedByUserId")]
        public User? GeneratedBy { get; set; }
    }

    public enum ReportType
    {
        Daily,
        Weekly,
        Monthly,
        Custom
    }

    public enum ReportFormat
    {
        PDF,
        Excel,
        CSV
    }
}
