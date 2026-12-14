using System;

namespace FlashSaleSystem.Models;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerId { get; set; } = "";
    public string ProductId { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsVip { get; set; }

    public decimal TotalAmount => Price * Quantity;
}