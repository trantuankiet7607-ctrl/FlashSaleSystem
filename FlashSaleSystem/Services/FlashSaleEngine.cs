using System;
using System.Collections.Generic;
using FlashSaleSystem.Algorithms;
using FlashSaleSystem.DataStructures;
using FlashSaleSystem.Models;

namespace FlashSaleSystem.Services;

public class SimulationResult
{
    public int TotalIncoming { get; set; }
    public int QueueDroppedCount { get; set; }
    public int DuplicateCount { get; set; }
    public int InvalidQuantityCount { get; set; }
    public int UnknownProductCount { get; set; }
    public int OutOfStockCount { get; set; }
    public int SuccessCount { get; set; }
    public List<Order> ProcessedOrders { get; set; } = new();
    public List<string> Logs { get; set; } = new();
}

public class FlashSaleEngine
{
    private const int InitialQueueCapacity = 16;
    private readonly int _queueCapacity;

    public FlashSaleEngine(int queueCapacity = 50000)
    {
        if (queueCapacity < 1)
            throw new ArgumentOutOfRangeException(nameof(queueCapacity), "QueueCapacity phải >= 1.");
        _queueCapacity = queueCapacity;
    }

    public static List<Product> CreateSampleProducts(int count = 50, int stockPerProduct = 15)
    {
        var products = new List<Product>(count);
        for (int i = 1; i <= count; i++)
        {
            products.Add(new Product
            {
                ProductId = DataGenerator.FormatProductId(i),
                Name = $"Sản phẩm Flash Sale #{i}",
                Price = i * 100000m,
                Stock = stockPerProduct
            });
        }
        return products;
    }

    // Trích phần số nguyên dương ở cuối mã sản phẩm ("SP-001" -> 1). Trả về -1 nếu không hợp lệ.
    public static int ParseProductKey(string? productId)
    {
        if (string.IsNullOrEmpty(productId)) return -1;

        int i = productId.Length - 1;
        while (i >= 0 && char.IsDigit(productId[i]))
        {
            i--;
        }

        string numberPart = productId.Substring(i + 1);
        if (int.TryParse(numberPart, out int key) && key > 0)
        {
            return key;
        }

        return -1;
    }

    public SimulationResult RunSimulation(List<Product> products, List<Order> incomingOrders)
    {
        if (products == null) throw new ArgumentNullException(nameof(products));
        if (incomingOrders == null) throw new ArgumentNullException(nameof(incomingOrders));

        var result = new SimulationResult
        {
            TotalIncoming = incomingOrders.Count
        };

        var orderQueue = new CircularQueue<Order>(Math.Min(_queueCapacity, InitialQueueCapacity));
        var seenOrders = new HashTableChaining();
        var productMap = new Dictionary<string, Product>();
        var productKeys = new List<int>();

        foreach (var product in products)
        {
            if (product == null)
                throw new ArgumentException("Danh mục sản phẩm chứa phần tử null.", nameof(products));
            if (product.Stock < 0)
                throw new ArgumentException($"Tồn kho sản phẩm {product.ProductId} không được âm.", nameof(products));
            if (product.Price < 0)
                throw new ArgumentException($"Đơn giá sản phẩm {product.ProductId} không được âm.", nameof(products));

            int key = ParseProductKey(product.ProductId);
            if (key <= 0)
                throw new ArgumentException($"ProductId không hợp lệ: {product.ProductId}", nameof(products));
            if (!productMap.TryAdd(product.ProductId, product))
                throw new ArgumentException($"ProductId bị trùng: {product.ProductId}", nameof(products));

            productKeys.Add(key);
        }

        // Xáo trộn thứ tự khóa trước khi nạp BST để tránh suy biến thành cây lệch
        var rng = new Random(42);
        for (int i = productKeys.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int tmp = productKeys[i];
            productKeys[i] = productKeys[j];
            productKeys[j] = tmp;
        }

        var inventoryTree = new BinarySearchTree();
        foreach (int key in productKeys)
        {
            if (!inventoryTree.Them(key))
                throw new ArgumentException($"Trùng khóa số trên cây BST: {key}.", nameof(products));
        }

        // CHẶNG 1: Tiếp nhận vào CircularQueue<Order> (R1)
        foreach (var order in incomingOrders)
        {
            if (order == null)
                throw new ArgumentException("Danh sách đơn hàng chứa phần tử null.", nameof(incomingOrders));

            if (orderQueue.Count >= _queueCapacity)
            {
                result.QueueDroppedCount++;
                continue;
            }
            orderQueue.Enqueue(order);
        }

        // CHẶNG 2: Lọc trùng OrderId bằng HashTableChaining (R2)
        var validOrders = new List<Order>();
        while (!orderQueue.IsEmpty)
        {
            Order current = orderQueue.Dequeue();

            if (!seenOrders.Add(current.OrderId.ToString()))
            {
                result.DuplicateCount++;
                if (result.Logs.Count < 30)
                    result.Logs.Add($"[TRÙNG ĐƠN] Order #{current.OrderId} bị loại.");
                continue;
            }

            validOrders.Add(current);
        }

        // CHẶNG 3: Sắp xếp ưu tiên VIP ổn định bằng MergeSort (R3)
        Order[] sortedOrders = validOrders.ToArray();
        SortAlgorithms.MergeSort(sortedOrders);

        // CHẶNG 4: Tra cứu sản phẩm trên BST, áp giá từ danh mục & trừ tồn kho (R4)
        foreach (var order in sortedOrders)
        {
            if (order.Quantity <= 0)
            {
                result.InvalidQuantityCount++;
                continue;
            }

            int pidKey = ParseProductKey(order.ProductId);
            bool existsInTree = pidKey > 0 && inventoryTree.TimKiem(pidKey);

            if (!existsInTree || !productMap.TryGetValue(order.ProductId, out Product? product))
            {
                result.UnknownProductCount++;
                continue;
            }

            if (product.Stock < order.Quantity)
            {
                result.OutOfStockCount++;
                continue;
            }

            order.Price = product.Price; // Luôn lấy đơn giá niêm yết từ danh mục sản phẩm
            product.Stock -= order.Quantity;
            result.SuccessCount++;
            result.ProcessedOrders.Add(order);
        }

        return result;
    }
}