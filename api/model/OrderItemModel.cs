using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.model;

[Table("OrderItem")]
public class OrderItemModel
{    
    [Required]
    public long OrderId { get; set; }
    [Required]
    [JsonIgnore]
    public OrderModel Order { get; set; } = null!;
    
    [Required]
    public long ProductId { get; set; }
    [Required]
    public ProductModel Product { get; set; } = null!;
    
    [Required]
    public int Quantity { get; set; } = 1;

    public OrderItemModel() { }
    public OrderItemModel(long orderId, long productId, int quantity)
    {
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
    }
    
    public decimal CalculatePrice()
    {
        return this.Product.Price * this.Quantity;
    }
    
    public void UpdateQuantity(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Quantidade inválida");

        Quantity = quantity;
    }

    
}