namespace FlashSaleSystem.Models;

public class Product
{
    public string ProductId { get; set; } = "";
    public string Name { get; set; } = "";
    public double Price { get; set; }
    public int Stock { get; set; }
}