using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartTourism.Models
{
    [Table("Bookings")]
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int TourPackageId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        [Display(Name = "Time Slot")]
        public TimeSpan TimeSlot { get; set; }

        [Required]
        [Range(1, 50)]
        [Display(Name = "Number of Guests")]
        public int NumberOfPax { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Total Amount (PHP)")]
        public decimal TotalAmount { get; set; }

        [Required]
        public string Status { get; set; } = "Pending"; // Pending | Confirmed | Cancelled | Completed

        [DataType(DataType.MultilineText)]
        [Display(Name = "Special Requests")]
        public string? SpecialRequests { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Reference #")]
        public string ReferenceNumber { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        [ForeignKey(nameof(TourPackageId))]
        public TourPackage? TourPackage { get; set; }

        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
