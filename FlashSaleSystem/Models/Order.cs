namespace FlashSaleSystem.Models;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerId { get; set; } = "";
    public string ProductId { get; set; } = "";
    public int Quantity { get; set; }
    public double TotalAmount { get; set; }
    public bool IsVip { get; set; }
}