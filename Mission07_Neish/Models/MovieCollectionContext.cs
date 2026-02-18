using Microsoft.EntityFrameworkCore;

namespace Mission07_Neish.Models;

public class MovieCollectionContext : DbContext
{
    public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>()
            .ToTable("Movies");

        modelBuilder.Entity<Category>()
            .ToTable("Categories");
    }
}
