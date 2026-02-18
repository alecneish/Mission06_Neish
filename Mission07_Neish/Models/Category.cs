using System.ComponentModel.DataAnnotations;

namespace Mission07_Neish.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required]
    public string CategoryName { get; set; } = string.Empty;
}
