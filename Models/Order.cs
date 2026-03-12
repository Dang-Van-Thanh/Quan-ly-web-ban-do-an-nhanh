using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FastFoodApp.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    [BindNever]
    public ApplicationUser? User { get; set; }

    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public bool IsCancelled { get; set; } = false;

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
