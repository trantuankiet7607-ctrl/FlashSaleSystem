using System;
using System.Linq;
using System.Text;
using FlashSaleSystem.Services;
using FlashSaleSystem.Tests;

Console.OutputEncoding = Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n=== HỆ THỐNG XỬ LÝ ĐƠN HÀNG FLASH SALE ===");
    Console.WriteLine("1. Chạy mô phỏng luồng Flash Sale (1.000 đơn)");
    Console.WriteLine("2. Chạy Benchmark đo tốc độ & bộ nhớ cấp phát");
    Console.WriteLine("3. Chạy bộ kiểm thử tự động (15 Test Cases)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn chức năng: ");

    string? choice = Console.ReadLine();
    if (choice == null || choice.Trim() == "0") break;

    switch (choice.Trim())
    {
        case "1":
            RunSimulationDemo();
            break;
        case "2":
            RunBenchmarkDemo();
            break;
        case "3":
            RunTestsDemo();
            break;
        default:
            Console.WriteLine("Lựa chọn không hợp lệ, vui lòng nhập 0, 1, 2 hoặc 3.");
            break;
    }
}

static void RunSimulationDemo()
{
    var products = FlashSaleEngine.CreateSampleProducts(count: 50, stockPerProduct: 15);
    var orders = DataGenerator.Generate(1000, seed: 1);
    var result = new FlashSaleEngine().RunSimulation(products, orders);

    Console.WriteLine($"\nTổng đơn nhận: {result.TotalIncoming}");
    Console.WriteLine($"Đơn thành công: {result.SuccessCount}");
    Console.WriteLine($"Đơn trùng bị loại (HashTable): {result.DuplicateCount}");
    Console.WriteLine($"Đơn hết hàng (BST & Stock): {result.OutOfStockCount}");
    Console.WriteLine($"Đơn sai mã sản phẩm: {result.UnknownProductCount}");
    Console.WriteLine($"Đơn số lượng <= 0: {result.InvalidQuantityCount}");
    Console.WriteLine($"Đơn rớt do đầy hàng đợi: {result.QueueDroppedCount}");

    Console.WriteLine("\nTop 5 đơn được duyệt ưu tiên đầu tiên:");
    for (int i = 0; i < Math.Min(5, result.ProcessedOrders.Count); i++)
    {
        var o = result.ProcessedOrders[i];
        Console.WriteLine($"  #{i + 1}: OrderId={o.OrderId} | VIP={o.IsVip} | SL={o.Quantity} | Tổng tiền={o.TotalAmount:N0}đ | Mã={o.ProductId}");
    }
}

static void RunBenchmarkDemo()
{
    Console.WriteLine("\nĐang chạy Benchmark (N=1.000 và N=10.000), vui lòng đợi...");
    var metrics = new BenchmarkRunner().RunAllBenchmarks(new[] { 1000, 10000 });

    Console.WriteLine($"\n{"Nhóm",-18} | {"Thuật toán",-30} | {"Thời gian (ms)",14} | {"Cấp phát (KB)",14}");
    Console.WriteLine(new string('-', 86));
    foreach (var m in metrics)
    {
        Console.WriteLine($"{m.Category,-18} | {m.AlgorithmName,-30} | {m.ElapsedMs,14:F3} | {m.MemoryBytes / 1024.0,14:F1}");
    }
}

static void RunTestsDemo()
{
    var tests = new TestCases().RunAll();
    foreach (var t in tests)
    {
        Console.WriteLine($"[{(t.Passed ? "PASS" : "FAIL")}] {t.Name} -> {t.Detail}");
    }

    int passed = tests.Count(t => t.Passed);
    Console.WriteLine($"\nTổng kết: {passed}/{tests.Count} PASS");
}