using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EGreeting.Models
{
    // ─── Identity User ──────────────────────────────────────────────────────────
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Department { get; set; } = string.Empty;

        public string Role { get; set; } = "Employee"; // HR | Employee

        public DateTime DateJoined { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<SentGreeting> SentGreetings { get; set; } = new List<SentGreeting>();
        public ICollection<SentGreeting> ReceivedGreetings { get; set; } = new List<SentGreeting>();
        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
    }

    // ─── Greeting Card Template ──────────────────────────────────────────────────
    public class GreetingCard
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty; // Birthday | Anniversary | Wedding | Achievement | Flower | Gift | Festival

        public string ImageUrl { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<SentGreeting> SentGreetings { get; set; } = new List<SentGreeting>();
    }

    // ─── Sent Greeting ────────────────────────────────────────────────────────────
    public class SentGreeting
    {
        public int Id { get; set; }

        [Required]
        public string SenderId { get; set; } = string.Empty;

        [Required]
        public string RecipientId { get; set; } = string.Empty;

        public int GreetingCardId { get; set; }

        [Required, MaxLength(500)]
        public string PersonalMessage { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        public DateTime? ReadAt { get; set; }

        // Navigation
        public ApplicationUser Sender { get; set; } = null!;
        public ApplicationUser Recipient { get; set; } = null!;
        public GreetingCard Card { get; set; } = null!;
    }

    // ─── Reminder ─────────────────────────────────────────────────────────────────
    public class Reminder
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        public string EventType { get; set; } = string.Empty; // Birthday | Anniversary | Meeting | Custom

        public bool NotifyHR { get; set; } = false;

        public bool IsNotified { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ApplicationUser User { get; set; } = null!;
    }

    // ─── View Models ──────────────────────────────────────────────────────────────
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;
    }

    public class SendGreetingViewModel
    {
        public string RecipientId { get; set; } = string.Empty;
        public int GreetingCardId { get; set; }
        public string PersonalMessage { get; set; } = string.Empty;

        // Populated for view
        public List<ApplicationUser> Employees { get; set; } = new();
        public List<GreetingCard> Cards { get; set; } = new();
    }

    public class InboxViewModel
    {
        public List<SentGreeting> Received { get; set; } = new();
        public List<SentGreeting> Sent { get; set; } = new();
        public int UnreadCount { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalEmployees { get; set; }
        public int TotalGreetingsSent { get; set; }
        public int TotalGreetingsReceived { get; set; }
        public int UnreadGreetings { get; set; }
        public int PendingReminders { get; set; }
        public List<SentGreeting> RecentGreetings { get; set; } = new();
        public List<Reminder> UpcomingReminders { get; set; } = new();
    }

    public class AddReminderViewModel
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        public string EventType { get; set; } = "Custom";

        public bool NotifyHR { get; set; } = false;
    }

    public class HRReportViewModel
    {
        public List<ApplicationUser> AllEmployees { get; set; } = new();
        public List<SentGreeting> AllGreetings { get; set; } = new();
        public List<Reminder> AllReminders { get; set; } = new();
        public Dictionary<string, int> GreetingsByCategory { get; set; } = new();
        public Dictionary<string, int> GreetingsByEmployee { get; set; } = new();
    }
}
