using System.ComponentModel.DataAnnotations;

namespace Prog30kA2.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required")]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Genre is required")]
    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10000")]
    public decimal Price { get; set; }

    public bool IsPremium { get; set; }

    // Calculated property for display price
    public decimal DisplayPrice => IsPremium ? Price + 15 : Price;
}
