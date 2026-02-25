using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6_Ward.Models
{
    // Movie database
    public class Movie
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MovieId { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [Required]
        [Range(1888, 2100, ErrorMessage = "Enter a valid year.")]
        public int Year { get; set; }

        public string? Director { get; set; }

        [Required]
        public string? Rating { get; set; }

        [Required]
        public bool Edited { get; set; }

        public string? LentTo { get; set; }

        [MaxLength(25)]
        public string? Notes { get; set; }

        [Required]
        public bool CopiedToPlex { get; set; }

        // Foreign key + navigation
        public int? CategoryId { get; set; }   // allow NULL from DB
        public Category? Category { get; set; }
        
    }

}