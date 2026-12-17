using System.ComponentModel.DataAnnotations;

namespace hits.blazor.ecoshop.svaykinve.Models;

public class Review : BaseEntity
{
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required(ErrorMessage = "Укажите ваше имя")]
    [StringLength(50, ErrorMessage = "Не более 50 символов")]
    public string Author { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Оценка от 1 до 5")]
    public int Rating { get; set; } = 5;

    [Required(ErrorMessage = "Напишите текст отзыва")]
    [StringLength(500, ErrorMessage = "Не более 500 символов")]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
