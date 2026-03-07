using System.ComponentModel.DataAnnotations;

namespace Mission06_Neish.Models;

public class Genre
{
    [Key]
    public int GenreId { get; set; }

    [Required]
    public string GenreName { get; set; } = string.Empty;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}