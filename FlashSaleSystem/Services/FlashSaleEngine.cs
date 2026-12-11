using System;
using System.Collections.Generic;
using FlashSaleSystem.Models;
using FlashSaleSystem.DataStructures;
using FlashSaleSystem.Algorithms;

namespace FlashSaleSystem.Services
{
    public class SimulationResult
    {
        public int TotalIncoming { get; set; }
        public int QueueDroppedCount { get; set; }
        public int DuplicateCount { get; set; }
        public int OutOfStockCount { get; set; }
        public int SuccessCount { get; set; }
        public List<Order> ProcessedOrders { get; set; } = new();
        public List<string> Logs { get; set; } = new();
    }

    public class FlashSaleEngine
    {
        private readonly int _queueCapacity;

        public FlashSaleEngine(int queueCapacity = 50000)
        {
            _queueCapacity = queueCapacity;
        }

        public static List<Product> CreateSampleProducts(int count = 50, int stockPerProduct = 15)
        {
            var products = new List<Product>();
            for (int i = 1; i <= count; i++)
            {
                products.Add(new Product
                {
                    ProductId = i.ToString(),
                    Name = $"Sản phẩm Flash Sale #{i}",
                    Price = i * 100000,
                    Stock = stockPerProduct
                });
            }
            return products;
        }

        public SimulationResult RunSimulation(List<Product> products, List<Order> incomingOrders)
        {
            var result = new SimulationResult
            {
                TotalIncoming = incomingOrders.Count
            };

            var orderQueue = new CircularQueue<Order>(_queueCapacity);
            var seenOrders = new HashTableChaining(Math.Max(101, incomingOrders.Count * 2));
            var inventoryTree = new BinarySearchTree();
            var productMap = new Dictionary<string, Product>();

            foreach (var product in products)
            {
                productMap[product.ProductId] = product;
                inventoryTree.Them(ParseProductKey(product.ProductId));
            }

            // CHẶNG 1 (TV1): Tiếp nhận đơn hàng vào hàng đợi vòng CircularQueue<Order>
            foreach (var order in incomingOrders)
            {
                if (orderQueue.Count >= _queueCapacity)
                {
                    result.QueueDroppedCount++;
                    continue;
                }
                orderQueue.Enqueue(order);
            }

            // CHẶNG 2 (TV2): Rút đơn từ hàng đợi và lọc trùng mã đơn bằng HashTableChaining
            var validOrders = new List<Order>();
            while (!orderQueue.IsEmpty)
            {
                Order current = orderQueue.Dequeue();
                string orderKey = current.OrderId.ToString();

                if (seenOrders.Contains(orderKey))
                {
                    result.DuplicateCount++;
                    if (result.Logs.Count < 30)
                        result.Logs.Add($"[TRÙNG ĐƠN] Order #{current.OrderId} bị loại.");
                    continue;
                }

                seenOrders.Add(orderKey);
                validOrders.Add(current);
            }

            // CHẶNG 3 (TV3): Sắp xếp ưu tiên khách VIP bằng MergeSort
            Order[] sortedOrders = validOrders.ToArray();
            SortAlgorithms.MergeSort(sortedOrders);

            // CHẶNG 4 (TV3): Tra cứu sản phẩm trên cây BST & trừ tồn kho
            foreach (var order in sortedOrders)
            {
                if (order.Quantity <= 0)
                {
                    result.OutOfStockCount++;
                    if (result.Logs.Count < 30)
                        result.Logs.Add($"[SỐ LƯỢNG LỖI] Order #{order.OrderId} có số lượng không hợp lệ ({order.Quantity}).");
                    continue;
                }

                int pidKey = ParseProductKey(order.ProductId);
                bool existsInTree = inventoryTree.TimKiem(pidKey);

                if (!existsInTree || !productMap.TryGetValue(order.ProductId, out Product? product) || product.Stock < order.Quantity)
                {
                    result.OutOfStockCount++;
                    if (result.Logs.Count < 30)
                        result.Logs.Add($"[HẾT HÀNG] Order #{order.OrderId} (SP #{order.ProductId}) không đủ tồn kho.");
                    continue;
                }

                product.Stock -= order.Quantity;
                result.SuccessCount++;
                result.ProcessedOrders.Add(order);
            }

            return result;
        }

        private static int ParseProductKey(string productId)
        {
            return int.TryParse(productId, out int id) ? id : Math.Abs(productId.GetHashCode());
        }
    }
}