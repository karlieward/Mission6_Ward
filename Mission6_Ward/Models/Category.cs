using System.ComponentModel.DataAnnotations;

namespace Mission6_Ward.Models

// Category table with ID and Name
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = null!;
    }
}