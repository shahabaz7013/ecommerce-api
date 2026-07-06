using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ecommerce_api.Models;

[Table("CartItems")]
public class CartItem
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("ProductId")]
    public string ProductId { get; set; } = string.Empty;

    [Column("ProductTitle")]
    public string ProductTitle { get; set; } = string.Empty;

    [Column("ProductImage")]
    public string ProductImage { get; set; } = string.Empty;

    [Column("ProductPrice")]
    public decimal ProductPrice { get; set; }

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("AddedAt")]
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    [Column("UpdatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
