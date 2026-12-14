using System;
using System.Collections.Generic;
using System.Linq;
using FlashSaleSystem.Algorithms;
using FlashSaleSystem.DataStructures;
using FlashSaleSystem.Models;
using FlashSaleSystem.Services;

namespace FlashSaleSystem.Tests;

public class TestCaseResult
{
    public string Name { get; set; } = "";
    public bool Passed { get; set; }
    public string Detail { get; set; } = "";
}

public class TestCases
{
    public List<TestCaseResult> RunAll()
    {
        var tests = new List<Func<TestCaseResult>>
        {
            TestValidOrderAndStockDeduction,   // TC01
            TestDuplicateOrderBlocked,         // TC02
            TestOutOfStockRejected,            // TC03
            TestVipPriorityOrdering,           // TC04
            TestQueueOverflowHandled,          // TC05
            TestBinarySearch,                  // TC06
            TestSentinelSearch,                // TC07
            TestBinarySearchTreeOperations,    // TC08
            TestInvalidQuantityRejected,       // TC09
            TestNonExistentProductRejected,    // TC10
            TestCircularQueueWrapAndResize,    // TC11 (Mới)
            TestHashTableResizeAndRemove,      // TC12 (Mới)
            TestSortStabilityAndEdgeCases,     // TC13 (Mới)
            TestSentinelInPlaceAndParseKey,    // TC14 (Mới)
            TestFullPipelineInvariants         // TC15 (Mới)
        };

        var results = new List<TestCaseResult>();
        foreach (var test in tests)
        {
            try
            {
                results.Add(test());
            }
            catch (Exception ex)
            {
                results.Add(new TestCaseResult
                {
                    Name = test.Method.Name,
                    Passed = false,
                    Detail = $"Lỗi ngoại lệ: {ex.GetType().Name} - {ex.Message}"
                });
            }
        }
        return results;
    }

    private static Product MakeProduct(string id, int stock, double price = 1000) =>
        new Product { ProductId = id, Name = "SP " + id, Price = price, Stock = stock };

    private static TestCaseResult Result(string name, bool ok, string detail) =>
        new TestCaseResult { Name = name, Passed = ok, Detail = detail };

    private static bool CheckVipFirst(IList<Order> orders)
    {
        bool seenNormal = false;
        foreach (var o in orders)
        {
            if (!o.IsVip) seenNormal = true;
            else if (seenNormal) return false;
        }
        return true;
    }

    private static bool CheckStableOrder(IList<Order> orders)
    {
        int lastVip = int.MinValue;
        int lastNormal = int.MinValue;
        foreach (var o in orders)
        {
            if (o.IsVip)
            {
                if (o.OrderId <= lastVip) return false;
                lastVip = o.OrderId;
            }
            else
            {
                if (o.OrderId <= lastNormal) return false;
                lastNormal = o.OrderId;
            }
        }
        return true;
    }

    // ---------- TC01 - TC10 ----------

    private TestCaseResult TestValidOrderAndStockDeduction()
    {
        var products = new List<Product> { MakeProduct("SP-001", 5, 20000) };
        var orders = new List<Order> { new Order { OrderId = 101, ProductId = "SP-001", Quantity = 2, Price = 20000, IsVip = true } };

        var res = new FlashSaleEngine().RunSimulation(products, orders);
        bool ok = res.SuccessCount == 1 && products[0].Stock == 3 && res.ProcessedOrders[0].TotalAmount == 40000;
        return Result("TC01 - Đơn hợp lệ & trừ tồn kho", ok, $"Thành công: {res.SuccessCount}, Tồn còn: {products[0].Stock}");
    }

    private TestCaseResult TestDuplicateOrderBlocked()
    {
        var products = new List<Product> { MakeProduct("SP-001", 10, 20000) };
        var orders = new List<Order>
        {
            new Order { OrderId = 101, ProductId = "SP-001", Quantity = 1, Price = 20000 },
            new Order { OrderId = 101, ProductId = "SP-001", Quantity = 1, Price = 20000 }
        };

        var res = new FlashSaleEngine().RunSimulation(products, orders);
        bool ok = res.SuccessCount == 1 && res.DuplicateCount == 1 && products[0].Stock == 9;
        return Result("TC02 - Chặn trùng mã đơn (HashTableChaining)", ok, $"Thành công: {res.SuccessCount}, Bị chặn trùng: {res.DuplicateCount}");
    }

    private TestCaseResult TestOutOfStockRejected()
    {
        var products = new List<Product> { MakeProduct("SP-001", 1, 30000) };
        var orders = new List<Order>
        {
            new Order { OrderId = 201, ProductId = "SP-001", Quantity = 1, Price = 30000, IsVip = true },
            new Order { OrderId = 202, ProductId = "SP-001", Quantity = 1, Price = 30000, IsVip = false }
        };

        var res = new FlashSaleEngine().RunSimulation(products, orders);
        bool ok = res.SuccessCount == 1 && res.OutOfStockCount == 1 && products[0].Stock == 0;
        return Result("TC03 - Từ chối đơn hết hàng (BST & Stock)", ok, $"Thành công: {res.SuccessCount}, Hết hàng: {res.OutOfStockCount}");
    }

    private TestCaseResult TestVipPriorityOrdering()
    {
        var products = new List<Product> { MakeProduct("SP-001", 1, 30000) };
        var orders = new List<Order>
        {
            new Order { OrderId = 201, ProductId = "SP-001", Quantity = 1, Price = 30000, IsVip = false },
            new Order { OrderId = 202, ProductId = "SP-001", Quantity = 1, Price = 30000, IsVip = true }
        };

        var res = new FlashSaleEngine().RunSimulation(products, orders);
        bool ok = res.SuccessCount == 1 && res.ProcessedOrders.Count == 1 && res.ProcessedOrders[0].OrderId == 202;
        string detail = res.ProcessedOrders.Count > 0
            ? $"Đơn được duyệt: #{res.ProcessedOrders[0].OrderId} (VIP={res.ProcessedOrders[0].IsVip})"
            : "Không có đơn nào được duyệt";
        return Result("TC04 - Ưu tiên khách VIP khi tranh mua (MergeSort)", ok, detail);
    }

    private TestCaseResult TestQueueOverflowHandled()
    {
        var products = new List<Product> { MakeProduct("SP-001", 10, 500) };
        var orders = new List<Order>
        {
            new Order { OrderId = 301, ProductId = "SP-001", Quantity = 1, Price = 500 },
            new Order { OrderId = 302, ProductId = "SP-001", Quantity = 1, Price = 500 }
        };

        var res = new FlashSaleEngine(queueCapacity: 1).RunSimulation(products, orders);
        bool ok = res.QueueDroppedCount == 1 && res.SuccessCount == 1;
        return Result("TC05 - Chống tràn hàng đợi (CircularQueue)", ok, $"Bị rớt do đầy queue: {res.QueueDroppedCount}");
    }

    private TestCaseResult TestBinarySearch()
    {
        int[] arr = { 10, 25, 40, 55, 70 };
        int found = SearchAlgorithms.BinarySearch(arr, 25);
        int missing = SearchAlgorithms.BinarySearch(arr, 99);
        bool ok = found == 1 && missing == -1;
        return Result("TC06 - Tìm kiếm nhị phân (BinarySearch)", ok, $"Tìm 25 -> index {found}, Tìm 99 -> {missing}");
    }

    private TestCaseResult TestSentinelSearch()
    {
        int[] arr = { 10, 25, 40, 55, 70 };
        int found = SearchAlgorithms.SentinelSearch(arr, 40);
        int missing = SearchAlgorithms.SentinelSearch(arr, 88);
        bool ok = found == 2 && missing == -1;
        return Result("TC07 - Tìm kiếm lính canh (SentinelSearch)", ok, $"Tìm 40 -> index {found}, Tìm 88 -> {missing}");
    }

    private TestCaseResult TestBinarySearchTreeOperations()
    {
        var bst = new BinarySearchTree();
        bst.Them(20);
        bst.Them(10);
        bst.Them(30);
        bool found = bst.TimKiem(10);
        int height = bst.ChieuCao();
        bool ok = found && !bst.TimKiem(99) && height == 2;
        return Result("TC08 - Thêm, tìm kiếm & chiều cao cây BST", ok, $"Tìm 10={found}, Chiều cao={height}");
    }

    private TestCaseResult TestInvalidQuantityRejected()
    {
        var products = new List<Product> { MakeProduct("SP-001", 5) };
        var orders = new List<Order> { new Order { OrderId = 401, ProductId = "SP-001", Quantity = 0, Price = 1000 } };

        var res = new FlashSaleEngine().RunSimulation(products, orders);
        bool ok = res.SuccessCount == 0 && res.OutOfStockCount == 1 && products[0].Stock == 5;
        return Result("TC09 - Chặn đơn có số lượng <= 0", ok, $"Thành công: {res.SuccessCount}, Tồn kho giữ nguyên: {products[0].Stock}");
    }

    private TestCaseResult TestNonExistentProductRejected()
    {
        var products = new List<Product> { MakeProduct("SP-001", 5, 500) };
        var orders = new List<Order> { new Order { OrderId = 501, ProductId = "SP-999", Quantity = 1, Price = 500 } };

        var res = new FlashSaleEngine().RunSimulation(products, orders);
        bool ok = res.SuccessCount == 0 && res.OutOfStockCount == 1 && products[0].Stock == 5;
        return Result("TC10 - Từ chối mã sản phẩm không có trên BST", ok, $"Thành công: {res.SuccessCount}, Bị từ chối: {res.OutOfStockCount}");
    }

    // ---------- TC11 - TC15 (5 Test Case mới) ----------

    private TestCaseResult TestCircularQueueWrapAndResize()
    {
        var q = new CircularQueue<int>(4);
        q.Enqueue(1); q.Enqueue(2); q.Enqueue(3); q.Enqueue(4);
        bool popOk = q.Dequeue() == 1 && q.Dequeue() == 2;
        q.Enqueue(5); q.Enqueue(6);
        q.Enqueue(7); // Kích hoạt Resize khi head = 2

        var drained = new List<int>();
        while (!q.IsEmpty) drained.Add(q.Dequeue());
        bool fifoOk = drained.SequenceEqual(new[] { 3, 4, 5, 6, 7 });

        bool ok = popOk && fifoOk && q.Capacity == 8;
        return Result("TC11 - CircularQueue: quay vòng & Resize giữ FIFO", ok,
            $"Thứ tự sau Resize: [{string.Join(",", drained)}], Sức chứa: {q.Capacity}");
    }

    private TestCaseResult TestHashTableResizeAndRemove()
    {
        var table = new HashTableChaining(4);
        for (int i = 1; i <= 100; i++) table.Add("ORD-" + i);

        bool grew = table.BucketCount > 4 && table.Count == 100;
        bool dupBlocked = !table.Add("ORD-50") && table.Count == 100;
        bool removed = table.Remove("ORD-50") && !table.Contains("ORD-50") && table.Count == 99;

        bool ok = grew && dupBlocked && removed && table.Contains("ORD-100");
        return Result("TC12 - HashTableChaining: Resize, trùng khóa & Remove", ok,
            $"Bucket: 4 -> {table.BucketCount}, Count sau xóa: {table.Count}");
    }

    private TestCaseResult TestSortStabilityAndEdgeCases()
    {
        var rng = new Random(11);
        var mergeArr = new Order[200];
        for (int i = 0; i < 200; i++)
            mergeArr[i] = new Order { OrderId = i + 1, IsVip = rng.Next(100) < 30 };

        var quickArr = (Order[])mergeArr.Clone();
        var insertArr = (Order[])mergeArr.Clone();

        SortAlgorithms.MergeSort(mergeArr);
        SortAlgorithms.QuickSort(quickArr);
        SortAlgorithms.InsertionSort(insertArr);

        var allVip = new Order[100];
        for (int i = 0; i < 100; i++) allVip[i] = new Order { OrderId = i + 1, IsVip = true };
        SortAlgorithms.QuickSort(allVip);

        bool mergeOk = CheckVipFirst(mergeArr) && CheckStableOrder(mergeArr);
        bool quickOk = CheckVipFirst(quickArr) && CheckVipFirst(allVip);
        bool insertOk = CheckVipFirst(insertArr) && CheckStableOrder(insertArr);

        bool ok = mergeOk && quickOk && insertOk;
        return Result("TC13 - Độ ổn định MergeSort & QuickSort/InsertionSort", ok,
            $"MergeSort ổn định: {mergeOk}, QuickSort: {quickOk}, InsertionSort ổn định: {insertOk}");
    }

    private TestCaseResult TestSentinelInPlaceAndParseKey()
    {
        int[] arr = { 10, 25, 40, 55, 70 };
        int[] backup = (int[])arr.Clone();
        bool foundLast = SearchAlgorithms.SentinelSearch(arr, 70) == 4;
        bool unchanged = arr.SequenceEqual(backup);

        bool parseOk = FlashSaleEngine.ParseProductKey("SP-001") == 1
                       && FlashSaleEngine.ParseProductKey("ABC") == -1
                       && FlashSaleEngine.ParseProductKey("SP-999999999999") == -1
                       && FlashSaleEngine.ParseProductKey("") == -1;

        bool ok = foundLast && unchanged && parseOk;
        return Result("TC14 - SentinelSearch tại chỗ & ParseProductKey an toàn", ok,
            $"Tìm phần tử cuối: {foundLast}, Mảng nguyên vẹn: {unchanged}, ParseKey an toàn: {parseOk}");
    }

    private TestCaseResult TestFullPipelineInvariants()
    {
        var products = FlashSaleEngine.CreateSampleProducts(50, 15);
        var orders = DataGenerator.Generate(1000, seed: 1);
        var res = new FlashSaleEngine().RunSimulation(products, orders);

        int soldUnits = res.ProcessedOrders.Sum(o => o.Quantity);
        int remainingStock = products.Sum(p => p.Stock);

        bool countsOk = res.SuccessCount == 279 && res.DuplicateCount == 61
                        && res.OutOfStockCount == 660 && res.QueueDroppedCount == 0;
        bool balanceOk = res.SuccessCount + res.DuplicateCount + res.OutOfStockCount + res.QueueDroppedCount == res.TotalIncoming;
        bool stockOk = products.All(p => p.Stock >= 0) && (50 * 15 - remainingStock == soldUnits);
        bool orderOk = CheckVipFirst(res.ProcessedOrders) && CheckStableOrder(res.ProcessedOrders);

        bool capThrows = false;
        try { _ = new FlashSaleEngine(queueCapacity: 0); } catch (ArgumentOutOfRangeException) { capThrows = true; }

        bool ok = countsOk && balanceOk && stockOk && orderOk && capThrows;
        return Result("TC15 - Bất biến toàn luồng 1.000 đơn (R1-R4) & tham số biên", ok,
            $"279/61/660/0: {countsOk}, Stock>=0: {stockOk}, VIP ổn định: {orderOk}");
    }
}