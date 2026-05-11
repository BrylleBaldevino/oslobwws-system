using System.ComponentModel.DataAnnotations;
using SmartTourism.Models;

namespace SmartTourism.ViewModels
{
    // Account ViewModels
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        [Phone]
        public string? PhoneNumber { get; set; }

        public string? Nationality { get; set; }
    }

    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    // Dashboard ViewModels
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalTours { get; set; }
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int ConfirmedBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int CancelledBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int TotalFeedbacks { get; set; }
        public double AverageRating { get; set; }
        public List<Booking> RecentBookings { get; set; } = new List<Booking>();
        public List<TourPackage> TopPackages { get; set; } = new List<TourPackage>();
        public List<MonthlyCount> MonthlyBookingCounts { get; set; } = new List<MonthlyCount>();
    }

    public class MonthlyCount
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int Count { get; set; }
        public string Label => new DateTime(Year, Month, 1).ToString("MMM yyyy");
    }

    // Feedback ViewModels
    public class FeedbackAnalyticsViewModel
    {
        public int TotalFeedbacks { get; set; }
        public double AverageOverall { get; set; }
        public double AverageGuide { get; set; }
        public double AverageSafety { get; set; }
        public double AverageValue { get; set; }
        public Dictionary<int, int> RatingDistribution { get; set; } = new Dictionary<int, int>();
        public string TopRatedTour { get; set; } = string.Empty;
        public List<Feedback> RecentFeedbacks { get; set; } = new List<Feedback>();
    }
}