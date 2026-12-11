using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using FlashSaleSystem.Models;
using FlashSaleSystem.DataStructures;
using FlashSaleSystem.Algorithms;

namespace FlashSaleSystem.Services
{
    public class BenchmarkMetric
    {
        public string Category { get; set; } = "";
        public string AlgorithmName { get; set; } = "";
        public int DataSize { get; set; }
        public double ElapsedMs { get; set; }
        public long MemoryBytes { get; set; }
    }

    public class BenchmarkRunner
    {
        public List<BenchmarkMetric> RunAllBenchmarks(int[]? sizes = null)
        {
            sizes ??= new[] { 1000, 10000 };
            var results = new List<BenchmarkMetric>();

            foreach (int n in sizes)
            {
                var orders = DataGenerator.Generate(n, 1);
                int targetId = orders[n - 1].OrderId;
                string targetKey = targetId.ToString();

                // 1. So sánh Hàng đợi: CircularQueue<Order> vs ListQueue<Order> (TV1)
                results.Add(Measure($"Queue (N={n})", "CircularQueue (O(1))", () =>
                {
                    var cq = new CircularQueue<Order>(n + 5);
                    foreach (var o in orders) cq.Enqueue(o);
                    while (!cq.IsEmpty) cq.Dequeue();
                }, n));

                results.Add(Measure($"Queue (N={n})", "ListQueue (O(N) Dequeue)", () =>
                {
                    var lq = new ListQueue<Order>();
                    foreach (var o in orders) lq.Enqueue(o);
                    while (!lq.IsEmpty) lq.Dequeue();
                }, n));

                // 2. So sánh Tìm kiếm: HashTable vs BinarySearch vs SentinelSearch (TV2 & TV3)
                var hashTable = new HashTableChaining(n * 2 + 1);
                foreach (var o in orders) hashTable.Add(o.OrderId.ToString());

                results.Add(Measure($"Search (N={n})", "HashTableChaining (O(1))", () =>
                {
                    for (int i = 0; i < 1000; i++) hashTable.Contains(targetKey);
                }, n));

                var sortedArr = orders.OrderBy(o => o.OrderId).ToArray();
                results.Add(Measure($"Search (N={n})", "BinarySearch (O(log N))", () =>
                {
                    for (int i = 0; i < 1000; i++) SearchAlgorithms.BinarySearch(sortedArr, targetId);
                }, n));

                var listForSentinel = new List<Order>(orders);
                results.Add(Measure($"Search (N={n})", "SentinelSearch (O(N))", () =>
                {
                    for (int i = 0; i < 1000; i++) SearchAlgorithms.SentinelSearch(listForSentinel, targetId);
                }, n));

                // 3. So sánh Sắp xếp: MergeSort vs QuickSort vs InsertionSort (TV3)
                results.Add(Measure($"Sort (N={n})", "MergeSort (O(N log N))", () =>
                {
                    var copy = orders.ToArray();
                    SortAlgorithms.MergeSort(copy);
                }, n));

                results.Add(Measure($"Sort (N={n})", "QuickSort (O(N log N))", () =>
                {
                    var copy = orders.ToArray();
                    SortAlgorithms.QuickSort(copy);
                }, n));

                if (n <= 10000)
                {
                    results.Add(Measure($"Sort (N={n})", "InsertionSort (O(N^2))", () =>
                    {
                        var copy = orders.ToArray();
                        SortAlgorithms.InsertionSort(copy);
                    }, n));
                }

                // 4. So sánh Cây BST (chèn ngẫu nhiên để cây cân bằng) vs Tìm kiếm tuyến tính (TV3)
                var bst = new BinarySearchTree();
                var keyList = Enumerable.Range(1, n).ToList();

                var rng = new Random(42);
                var shuffledKeys = keyList.OrderBy(_ => rng.Next()).ToList();
                foreach (int k in shuffledKeys)
                {
                    bst.Them(k);
                }

                int searchTarget = keyList[n - 1];

                results.Add(Measure($"Tree (N={n})", "BinarySearchTree (O(log N))", () =>
                {
                    for (int i = 0; i < 1000; i++) bst.TimKiem(searchTarget);
                }, n));

                results.Add(Measure($"Tree (N={n})", "List.Contains (O(N))", () =>
                {
                    for (int i = 0; i < 1000; i++) keyList.Contains(searchTarget);
                }, n));
            }

            return results;
        }

        private static BenchmarkMetric Measure(string category, string name, Action action, int size)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            long memBefore = GC.GetTotalMemory(true);

            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();

            long memAfter = GC.GetTotalMemory(false);
            return new BenchmarkMetric
            {
                Category = category,
                AlgorithmName = name,
                DataSize = size,
                ElapsedMs = Math.Round(sw.Elapsed.TotalMilliseconds, 3),
                MemoryBytes = Math.Max(0, memAfter - memBefore)
            };
        }
    }
}