using System.ComponentModel.DataAnnotations;

namespace Mission06_Neish.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Director { get; set; } = string.Empty;

    [Required]
    public int? Year { get; set; }

    [Required]
    public string Rating { get; set; } = string.Empty;

    [Required]
    public int GenreId { get; set; }

    public bool Edited { get; set; }

    public string? LentTo { get; set; }

    [MaxLength(25)]
    public string? Notes { get; set; }

    public Genre? Genre { get; set; }
}