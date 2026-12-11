using System;

namespace FlashSaleSystem.Models;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerId { get; set; } = "";
    public string ProductId { get; set; } = "";
    public int Quantity { get; set; }
    public double Price { get; set; }
    public DateTime CreatedAt { get; set; }

    private double _totalAmount;
    public double TotalAmount
    {
        get => _totalAmount > 0 ? _totalAmount : Price * Quantity;
        set => _totalAmount = value;
    }

    public bool IsVip { get; set; }
    public bool IsVIP
    {
        get => IsVip;
        set => IsVip = value;
    }
}