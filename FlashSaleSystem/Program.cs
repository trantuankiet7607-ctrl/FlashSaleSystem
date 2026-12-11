using System;
using System.Text;
using FlashSaleSystem.Services;
using FlashSaleSystem.Tests;

Console.OutputEncoding = Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n=== HỆ THỐNG XỬ LÝ ĐƠN HÀNG FLASH SALE ===");
    Console.WriteLine("1. Chạy mô phỏng luồng Flash Sale (1.000 đơn)");
    Console.WriteLine("2. Chạy Benchmark đo tốc độ & RAM");
    Console.WriteLine("3. Chạy bộ kiểm thử tự động (10 Test Cases)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn chức năng: ");

    string choice = Console.ReadLine() ?? "";
    if (choice == "0") break;

    if (choice == "1")
    {
        var products = FlashSaleEngine.CreateSampleProducts(count: 50, stockPerProduct: 15);
        var orders = DataGenerator.Generate(1000, seed: 1);
        var result = new FlashSaleEngine().RunSimulation(products, orders);

        Console.WriteLine($"\nTổng đơn nhận: {result.TotalIncoming}");
        Console.WriteLine($"Đơn thành công: {result.SuccessCount}");
        Console.WriteLine($"Đơn trùng bị loại (HashTable): {result.DuplicateCount}");
        Console.WriteLine($"Đơn hết hàng (BST): {result.OutOfStockCount}");
        Console.WriteLine($"Đơn rớt do đầy hàng đợi: {result.QueueDroppedCount}");

        Console.WriteLine("\nTop 5 đơn được duyệt ưu tiên đầu tiên:");
        for (int i = 0; i < Math.Min(5, result.ProcessedOrders.Count); i++)
        {
            var o = result.ProcessedOrders[i];
            Console.WriteLine($"  #{i + 1}: OrderId={o.OrderId} | VIP={o.IsVIP} | Tổng tiền={o.TotalAmount:N0}đ | SP={o.ProductId}");
        }
    }
    else if (choice == "2")
    {
        var metrics = new BenchmarkRunner().RunAllBenchmarks(new[] { 1000, 10000 });
        Console.WriteLine($"\n{"Nhóm",-18} | {"Thuật toán",-28} | {"Thời gian (ms)",14} | {"RAM (KB)",10}");
        Console.WriteLine(new string('-', 78));
        foreach (var m in metrics)
        {
            Console.WriteLine($"{m.Category,-18} | {m.AlgorithmName,-28} | {m.ElapsedMs,14:F3} | {m.MemoryBytes / 1024.0,10:F1}");
        }
    }
    else if (choice == "3")
    {
        var tests = new TestCases().RunAll();
        foreach (var t in tests)
        {
            Console.WriteLine($"[{(t.Passed ? "PASS" : "FAIL")}] {t.Name} -> {t.Detail}");
        }
    }
}