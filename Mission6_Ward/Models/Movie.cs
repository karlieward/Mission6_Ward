using System.ComponentModel.DataAnnotations;

namespace Mission6_Ward.Models;

// model page with all columns set up for the database
public class Movie
{
    [Key]
    [Required]
    public int MovieId { get; set; }
    public string Category { get; set; } = null!;
    public string Title { get; set; } = null!;
    public int Year { get; set; }
    public string Director { get; set; } = null!;
    public string Rating { get; set; } = null!;
    public bool? Edited { get; set; }      // optional
    public string? LentTo { get; set; }    // optional
    [MaxLength(25)]
    public string? Notes { get; set; }     // optional 
}