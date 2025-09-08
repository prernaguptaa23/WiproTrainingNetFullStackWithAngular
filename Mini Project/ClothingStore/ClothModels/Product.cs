using System.ComponentModel.DataAnnotations;

namespace ClothModels;

public class Product
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Product name is required")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be positive")]
    public decimal Price { get; set; }

    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Stock quantity is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock must be zero or more")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Size is required")]
    public string Size { get; set; } = "";

    [Url(ErrorMessage = "Image URL must be valid")]
    public string ImageUrl { get; set; } = "";
}
