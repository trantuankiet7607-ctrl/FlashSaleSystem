using System;
using System.Collections.Generic;
using FlashSaleSystem.Models;
using FlashSaleSystem.DataStructures;
using FlashSaleSystem.Algorithms;
using FlashSaleSystem.Services;

namespace FlashSaleSystem.Tests
{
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
            return new List<TestCaseResult>
            {
                TestValidOrderAndStockDeduction(),
                TestDuplicateOrderBlocked(),
                TestOutOfStockRejected(),
                TestVipPriorityOrdering(),
                TestQueueOverflowHandled(),
                TestBinarySearch(),
                TestSentinelSearch(),
                TestBinarySearchTreeOperations(),
                TestInvalidQuantityRejected(),
                TestNonExistentProductRejected()
            };
        }

        private TestCaseResult TestValidOrderAndStockDeduction()
        {
            var products = new List<Product> { new Product { ProductId = "1", Name = "iPhone", Price = 20000, Stock = 5 } };
            var orders = new List<Order> { new Order { OrderId = 101, ProductId = "1", Quantity = 2, Price = 20000, IsVIP = true } };

            var res = new FlashSaleEngine().RunSimulation(products, orders);
            bool ok = res.SuccessCount == 1 && products[0].Stock == 3;
            return new TestCaseResult { Name = "TC01 - Đơn hợp lệ & trừ tồn kho", Passed = ok, Detail = $"Thành công: {res.SuccessCount}, Tồn còn: {products[0].Stock}" };
        }

        private TestCaseResult TestDuplicateOrderBlocked()
        {
            var products = new List<Product> { new Product { ProductId = "1", Name = "iPhone", Price = 20000, Stock = 10 } };
            var orders = new List<Order>
            {
                new Order { OrderId = 101, ProductId = "1", Quantity = 1, Price = 20000 },
                new Order { OrderId = 101, ProductId = "1", Quantity = 1, Price = 20000 }
            };

            var res = new FlashSaleEngine().RunSimulation(products, orders);
            bool ok = res.SuccessCount == 1 && res.DuplicateCount == 1;
            return new TestCaseResult { Name = "TC02 - Chặn trùng mã đơn (HashTableChaining)", Passed = ok, Detail = $"Thành công: {res.SuccessCount}, Bị chặn trùng: {res.DuplicateCount}" };
        }

        private TestCaseResult TestOutOfStockRejected()
        {
            var products = new List<Product> { new Product { ProductId = "1", Name = "Laptop", Price = 30000, Stock = 1 } };
            var orders = new List<Order>
            {
                new Order { OrderId = 201, ProductId = "1", Quantity = 1, Price = 30000, IsVIP = true },
                new Order { OrderId = 202, ProductId = "1", Quantity = 1, Price = 30000, IsVIP = false }
            };

            var res = new FlashSaleEngine().RunSimulation(products, orders);
            bool ok = res.SuccessCount == 1 && res.OutOfStockCount == 1;
            return new TestCaseResult { Name = "TC03 - Từ chối đơn hết hàng (BST & Stock)", Passed = ok, Detail = $"Thành công: {res.SuccessCount}, Hết hàng: {res.OutOfStockCount}" };
        }

        private TestCaseResult TestVipPriorityOrdering()
        {
            var products = new List<Product> { new Product { ProductId = "1", Name = "Laptop", Price = 30000, Stock = 1 } };
            var orders = new List<Order>
            {
                new Order { OrderId = 201, ProductId = "1", Quantity = 1, Price = 30000, IsVIP = false },
                new Order { OrderId = 202, ProductId = "1", Quantity = 1, Price = 30000, IsVIP = true }
            };

            var res = new FlashSaleEngine().RunSimulation(products, orders);
            bool ok = res.SuccessCount == 1 && res.ProcessedOrders[0].OrderId == 202;
            return new TestCaseResult { Name = "TC04 - Ưu tiên khách VIP khi tranh mua (MergeSort)", Passed = ok, Detail = $"Đơn được duyệt: #{res.ProcessedOrders[0].OrderId} (VIP={res.ProcessedOrders[0].IsVIP})" };
        }

        private TestCaseResult TestQueueOverflowHandled()
        {
            var products = new List<Product> { new Product { ProductId = "1", Name = "Tai nghe", Price = 500, Stock = 10 } };
            var orders = new List<Order>
            {
                new Order { OrderId = 301, ProductId = "1", Quantity = 1, Price = 500 },
                new Order { OrderId = 302, ProductId = "1", Quantity = 1, Price = 500 },
                new Order { OrderId = 303, ProductId = "1", Quantity = 1, Price = 500 }
            };

            var res = new FlashSaleEngine(queueCapacity: 2).RunSimulation(products, orders);
            bool ok = res.QueueDroppedCount == 1 && res.SuccessCount == 2;
            return new TestCaseResult { Name = "TC05 - Chống tràn hàng đợi (CircularQueue)", Passed = ok, Detail = $"Bị rớt do đầy queue: {res.QueueDroppedCount}" };
        }

        private TestCaseResult TestBinarySearch()
        {
            var arr = new[]
            {
                new Order { OrderId = 10 },
                new Order { OrderId = 25 },
                new Order { OrderId = 40 }
            };
            int found = SearchAlgorithms.BinarySearch(arr, 25);
            int missing = SearchAlgorithms.BinarySearch(arr, 99);
            bool ok = found == 1 && missing == -1;
            return new TestCaseResult { Name = "TC06 - Tìm kiếm nhị phân (BinarySearch)", Passed = ok, Detail = $"Tìm 25 -> index {found}, Tìm 99 -> {missing}" };
        }

        private TestCaseResult TestSentinelSearch()
        {
            var list = new List<Order>
            {
                new Order { OrderId = 10 },
                new Order { OrderId = 25 },
                new Order { OrderId = 40 }
            };
            int found = SearchAlgorithms.SentinelSearch(list, 40);
            int missing = SearchAlgorithms.SentinelSearch(list, 88);
            bool ok = found == 2 && missing == -1 && list.Count == 3;
            return new TestCaseResult { Name = "TC07 - Tìm kiếm lính canh (SentinelSearch)", Passed = ok, Detail = $"Tìm 40 -> index {found}, Tìm 88 -> {missing}" };
        }

        private TestCaseResult TestBinarySearchTreeOperations()
        {
            var bst = new BinarySearchTree();
            bst.Them(20);
            bst.Them(10);
            bst.Them(30);
            bool ok = bst.TimKiem(10) && !bst.TimKiem(99) && bst.ChieuCao() >= 2;
            return new TestCaseResult { Name = "TC08 - Thêm, tìm kiếm & chiều cao cây BST", Passed = ok, Detail = $"Tìm 10={bst.TimKiem(10)}, Chiều cao={bst.ChieuCao()}" };
        }

        private TestCaseResult TestInvalidQuantityRejected()
        {
            var products = new List<Product> { new Product { ProductId = "1", Name = "Bàn phím", Price = 1000, Stock = 5 } };
            var orders = new List<Order> { new Order { OrderId = 401, ProductId = "1", Quantity = -2, Price = 1000 } };

            var res = new FlashSaleEngine().RunSimulation(products, orders);
            bool ok = res.SuccessCount == 0 && products[0].Stock == 5;
            return new TestCaseResult { Name = "TC09 - Chặn đơn có số lượng <= 0", Passed = ok, Detail = $"Thành công: {res.SuccessCount}, Tồn kho giữ nguyên: {products[0].Stock}" };
        }

        private TestCaseResult TestNonExistentProductRejected()
        {
            var products = new List<Product> { new Product { ProductId = "1", Name = "Chuột", Price = 500, Stock = 5 } };
            var orders = new List<Order> { new Order { OrderId = 501, ProductId = "999", Quantity = 1, Price = 500 } };

            var res = new FlashSaleEngine().RunSimulation(products, orders);
            bool ok = res.SuccessCount == 0 && res.OutOfStockCount == 1;
            return new TestCaseResult { Name = "TC10 - Từ chối mã sản phẩm không có trên BST", Passed = ok, Detail = $"Thành công: {res.SuccessCount}, Bị từ chối: {res.OutOfStockCount}" };
        }
    }
}