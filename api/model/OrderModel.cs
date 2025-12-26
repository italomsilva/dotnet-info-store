using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Api.model.enums;

namespace Api.model;

[Table("Order")]
public class OrderModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalValue { get; set; }

    public decimal Discount { get; set; }

    public ICollection<OrderItemModel> Products { get; set; } = null!;

    public PaymentMethodEnum PaymentMethod { get; set; }

    public OrderStatusEnum Status { get; set; }

    public long CustomerId { get; set; }

    public CustomerModel Customer { get; set; } = null!;

    public TrackingModel? Tracking { get; set; }

    public OrderModel() { }

    public OrderModel(long customerId)
    {
        OrderDate = DateTime.UtcNow;
        TotalValue = 0;
        Discount = 0;
        Status = OrderStatusEnum.Pending;
        PaymentMethod = PaymentMethodEnum.Other;
        CustomerId = customerId;
    }

    public decimal CalculateTotalValue()
    {
        TotalValue = 0;
        foreach (var p in Products)
        {
            TotalValue += p.CalculatePrice();
        }
        var result = TotalValue - this.Discount;
        return result < 0 ? 0 : result;
    }
}