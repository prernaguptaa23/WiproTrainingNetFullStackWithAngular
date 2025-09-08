using System.ComponentModel.DataAnnotations;

namespace ClothModels;

public class Cart
{
    [Key]
    public int CartItemId { get; set; }
    public int CustomerId { get; set; }
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int Quantity { get; set; }
}
