using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartTourism.Models
{
    [Table("Feedback")]
    public class Feedback
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        public int TourPackageId { get; set; }

        [Required]
        [Range(1, 5)]
        [Display(Name = "Overall Experience")]
        public int OverallRating { get; set; }

        [Required]
        [Range(1, 5)]
        [Display(Name = "Guide Rating")]
        public int GuideRating { get; set; }

        [Required]
        [Range(1, 5)]
        [Display(Name = "Safety Rating")]
        public int SafetyRating { get; set; }

        [Required]
        [Range(1, 5)]
        [Display(Name = "Value for Money")]
        public int ValueRating { get; set; }

        [DataType(DataType.MultilineText)]
        [StringLength(2000)]
        public string? Comments { get; set; }

        [Display(Name = "Submit Anonymously")]
        public bool IsAnonymous { get; set; } = false;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking? Booking { get; set; }

        [ForeignKey(nameof(TourPackageId))]
        public TourPackage? TourPackage { get; set; }

        // Computed
        [NotMapped]
        public double AverageScore =>
            (OverallRating + GuideRating + SafetyRating + ValueRating) / 4.0;
    }
}
