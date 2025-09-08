using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ClothModels;
public class OrderItem
{
    [Key]
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }       // navigation property to Order

    public int ProductId { get; set; }
    public Product? Product { get; set; }   // navigation property to Product

    public int Quantity { get; set; }
}
