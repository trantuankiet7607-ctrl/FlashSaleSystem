using System;
using System.Collections.Generic;
using FlashSaleSystem.Models;

namespace FlashSaleSystem.Services;

public static class DataGenerator
{
    public const int ProductCount = 50;

    public static string FormatProductId(int number) => $"SP-{number:D3}";

    public static List<Order> Generate(int n, int seed)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "Số lượng đơn không được âm.");

        Random rand = new Random(seed);
        List<Order> orders = new List<Order>(n);
        DateTime startTime = new DateTime(2026, 12, 12, 0, 0, 0);

        for (int i = 0; i < n; i++)
        {
            Order order = new Order();
            order.OrderId = i + 1;

            if (i > 0 && rand.Next(100) < 5)
            {
                int oldIndex = rand.Next(i);
                order.OrderId = orders[oldIndex].OrderId;
            }

            order.CustomerId = rand.Next(1, n / 5 + 2).ToString();
            order.ProductId = FormatProductId(rand.Next(1, ProductCount + 1));
            order.Quantity = rand.Next(1, 6);
            order.Price = rand.Next(10, 5001) * 1000m;
            order.IsVip = rand.Next(100) < 10;
            order.CreatedAt = startTime.AddMilliseconds(i * 10);

            orders.Add(order);
        }

        return orders;
    }
}