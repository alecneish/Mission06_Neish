using Microsoft.EntityFrameworkCore;

namespace Mission06_Neish.Models;

public class MovieCollectionContext : DbContext
{
    public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed genres
        modelBuilder.Entity<Genre>().HasData(
            new Genre { GenreId = 1, GenreName = "Action" },
            new Genre { GenreId = 2, GenreName = "Adventure" },
            new Genre { GenreId = 3, GenreName = "Animation" },
            new Genre { GenreId = 4, GenreName = "Comedy" },
            new Genre { GenreId = 5, GenreName = "Crime" },
            new Genre { GenreId = 6, GenreName = "Documentary" },
            new Genre { GenreId = 7, GenreName = "Drama" },
            new Genre { GenreId = 8, GenreName = "Family" },
            new Genre { GenreId = 9, GenreName = "Fantasy" },
            new Genre { GenreId = 10, GenreName = "Horror" },
            new Genre { GenreId = 11, GenreName = "Mystery" },
            new Genre { GenreId = 12, GenreName = "Romance" },
            new Genre { GenreId = 13, GenreName = "Sci-Fi" },
            new Genre { GenreId = 14, GenreName = "Thriller" },
            new Genre { GenreId = 15, GenreName = "Western" }
        );

        // Seed 3 favorite movies
        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                MovieId = 1,
                Title = "The Dark Knight",
                Director = "Christopher Nolan",
                Year = 2008,
                Rating = "PG-13",
                GenreId = 1,
                Edited = false,
                LentTo = null,
                Notes = null
            },
            new Movie
            {
                MovieId = 2,
                Title = "Inception",
                Director = "Christopher Nolan",
                Year = 2010,
                Rating = "PG-13",
                GenreId = 13,
                Edited = false,
                LentTo = null,
                Notes = null
            },
            new Movie
            {
                MovieId = 3,
                Title = "Interstellar",
                Director = "Christopher Nolan",
                Year = 2014,
                Rating = "PG-13",
                GenreId = 13,
                Edited = false,
                LentTo = null,
                Notes = "Mind-bending masterpiece"
            }
        );
    }
}