// ============================================
// Models/Notification.cs
// ============================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public NotificationType Type { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = "";

        [Required]
        public string Message { get; set; } = "";

        public bool IsRead { get; set; } = false;

        public bool IsSent { get; set; } = false;

        public NotificationChannel SentVia { get; set; } = NotificationChannel.System;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? ReadAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public User? User { get; set; }
    }

    public enum NotificationType
    {
        Late,
        Absent,
        Missing_TimeOut,
        Approval,
        System
    }

    public enum NotificationChannel
    {
        Email,
        SMS,
        System
    }
}
