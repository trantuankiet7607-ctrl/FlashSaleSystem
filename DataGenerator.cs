using System;
using System.Collections.Generic;

// ===== Order.cs TẠM: TV4 sẽ tạo bản chính thức, khi đó xoá class này =====
public class Order
{
    public int OrderId;
    public int CustomerId;
    public int ProductId;
    public int Quantity;
    public decimal Price;
    public bool IsVIP;
    public DateTime CreatedAt;
}
// ========================================================================

// Sinh dữ liệu đơn hàng mẫu.
// Dùng seed cố định để cả nhóm chạy cùng một bộ dữ liệu => số liệu benchmark so sánh được.
public static class DataGenerator
{
    // n: số đơn cần sinh (50.000 - 100.000)
    public static List<Order> Generate(int n, int seed)
    {
        Random rand = new Random(seed);
        List<Order> orders = new List<Order>();
        DateTime startTime = new DateTime(2026, 12, 12, 0, 0, 0);   // mốc thời gian cố định

        for (int i = 0; i < n; i++)
        {
            Order order = new Order();

            // Mặc định mã đơn tăng dần: 1, 2, 3, ...
            order.OrderId = i + 1;

            // Khoảng 5% đơn là đơn trùng: lấy lại OrderId của một đơn trước đó
            // (mô phỏng khách bấm đặt nhiều lần, để TV2 kiểm tra chống trùng)
            if (i > 0 && rand.Next(100) < 5)
            {
                int oldIndex = rand.Next(i);
                order.OrderId = orders[oldIndex].OrderId;
            }

            order.CustomerId = rand.Next(1, n / 5 + 2);        // khoảng 5 đơn mỗi khách
            order.ProductId = rand.Next(1, 51);                // 50 sản phẩm
            order.Quantity = rand.Next(1, 6);                  // mua 1 đến 5 cái
            order.Price = rand.Next(10, 5001) * 1000;          // giá 10.000đ đến 5.000.000đ
            order.IsVIP = rand.Next(100) < 10;                 // khoảng 10% khách VIP
            order.CreatedAt = startTime.AddMilliseconds(i * 10);   // đơn đến lần lượt, cách nhau 10ms

            orders.Add(order);
        }

        return orders;
    }
}

