using Microsoft.EntityFrameworkCore;

namespace Mission6_Ward.Models;

public class MovieFormContext : DbContext // context page setting up the class and inheritance
{
    public MovieFormContext(DbContextOptions<MovieFormContext> options) : base(options) { }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Category> Categories { get; set; }

}