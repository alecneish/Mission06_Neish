using System.ComponentModel.DataAnnotations;

namespace Mission07_Neish.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    [Required]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Year")]
    [Range(1888, int.MaxValue, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }

    [Display(Name = "Director")]
    public string? Director { get; set; }

    [Display(Name = "Rating")]
    public string? Rating { get; set; }

    [Required(ErrorMessage = "Please select whether the movie is edited.")]
    [Display(Name = "Edited")]
    public bool? Edited { get; set; }

    [Required(ErrorMessage = "Please select whether the movie is copied to Plex.")]
    [Display(Name = "Copied to Plex")]
    public bool? CopiedToPlex { get; set; }

    [Display(Name = "Lent To")]
    public string? LentTo { get; set; }

    [StringLength(25)]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }
}
