using System.ComponentModel.DataAnnotations;

namespace hits.blazor.ecoshop.svaykinve.Models;

public class Category : BaseEntity
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(16)]
    public string Icon { get; set; } = "🌿";

    public List<Product> Products { get; set; } = new();
}
