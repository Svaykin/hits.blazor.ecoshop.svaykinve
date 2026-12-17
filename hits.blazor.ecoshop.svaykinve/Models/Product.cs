using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hits.blazor.ecoshop.svaykinve.Models;

public class Product : BaseEntity
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [StringLength(16)]
    public string Icon { get; set; } = "🌱";

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<Review> Reviews { get; set; } = new();

    [NotMapped]
    public double AverageRating => Reviews.Count == 0 ? 0 : Reviews.Average(r => r.Rating);
}
