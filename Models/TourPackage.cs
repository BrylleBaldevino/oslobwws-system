using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartTourism.Models
{
    [Table("TourPackages")]
    public class TourPackage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Package Name")]
        public string PackageName { get; set; } = string.Empty;

        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Price Per Person (PHP)")]
        [Range(0.01, 99999.99)]
        public decimal PricePerPerson { get; set; }

        [Display(Name = "Max Capacity")]
        [Range(1, 200)]
        public int MaxCapacity { get; set; } = 20;

        [Display(Name = "Duration (minutes)")]
        [Range(1, 480)]
        public int DurationMinutes { get; set; } = 30;

        [Display(Name = "Available Slots")]
        public int AvailableSlots { get; set; } = 20;

        [Display(Name = "Includes Snorkel")]
        public bool IncludesSnorkel { get; set; } = false;

        [Display(Name = "Includes Life Vest")]
        public bool IncludesLifeVest { get; set; } = true;

        [Display(Name = "Includes Boat Ride")]
        public bool IncludesBoatRide { get; set; } = true;

        [StringLength(255)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

        // Computed
        [NotMapped]
        public double AverageRating => Feedbacks.Any()
            ? Feedbacks.Average(f => f.OverallRating)
            : 0;
    }
}
