using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hits.blazor.ecoshop.svaykinve.Models;

public class Order : BaseEntity
{
    [Required(ErrorMessage = "Укажите имя")]
    [StringLength(100, ErrorMessage = "Не более 100 символов")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите телефон")]
    [StringLength(30, ErrorMessage = "Не более 30 символов")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите адрес доставки")]
    [StringLength(300, ErrorMessage = "Не более 300 символов")]
    public string Address { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public List<OrderItem> Items { get; set; } = new();

    [NotMapped]
    public decimal Total => Items.Sum(i => i.Total);
}

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }

    [StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [NotMapped]
    public decimal Total => UnitPrice * Quantity;
}
