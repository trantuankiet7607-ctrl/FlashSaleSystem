using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using FlashSaleSystem.Algorithms;
using FlashSaleSystem.DataStructures;
using FlashSaleSystem.Models;

namespace FlashSaleSystem.Services;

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
    private const int WarmUpRuns = 2;
    private const int MeasuredRuns = 5;
    private const int QueryCount = 1000;
    private static int _sink;

    public List<BenchmarkMetric> RunAllBenchmarks(int[]? sizes = null)
    {
        sizes ??= new[] { 1000, 10000 };
        var results = new List<BenchmarkMetric>();

        foreach (int n in sizes)
        {
            var orders = DataGenerator.Generate(n, seed: 1);
            Order[] orderArray = orders.ToArray();

            var queryRng = new Random(7);
            int[] targetIds = new int[QueryCount];
            string[] targetKeys = new string[QueryCount];
            for (int i = 0; i < QueryCount; i++)
            {
                targetIds[i] = orders[queryRng.Next(n)].OrderId;
                targetKeys[i] = targetIds[i].ToString();
            }

            // 1. Nhóm Hàng đợi
            results.Add(MeasureAction($"Queue (N={n})", "CircularQueue (O(1))", () =>
            {
                var cq = new CircularQueue<Order>(16);
                foreach (var o in orders) cq.Enqueue(o);
                while (!cq.IsEmpty) _sink += cq.Dequeue().OrderId;
            }, n));

            results.Add(MeasureAction($"Queue (N={n})", "ListQueue (O(N) Dequeue)", () =>
            {
                var lq = new ListQueue<Order>();
                foreach (var o in orders) lq.Enqueue(o);
                while (!lq.IsEmpty) _sink += lq.Dequeue().OrderId;
            }, n));

            // 2. Nhóm Tìm kiếm (1.000 lượt truy vấn)
            var hashTable = new HashTableChaining(n * 2 + 1);
            foreach (var o in orders) hashTable.Add(o.OrderId.ToString());

            results.Add(MeasureAction($"Search (N={n})", "HashTableChaining (O(1))", () =>
            {
                int hits = 0;
                foreach (string key in targetKeys) if (hashTable.Contains(key)) hits++;
                _sink += hits;
            }, n));

            Order[] sortedArr = orders.OrderBy(o => o.OrderId).ToArray();
            results.Add(MeasureAction($"Search (N={n})", "BinarySearch (O(log N))", () =>
            {
                int found = 0;
                foreach (int id in targetIds) found += SearchAlgorithms.BinarySearch(sortedArr, id);
                _sink += found;
            }, n));

            var searchList = new List<Order>(orders);
            results.Add(MeasureAction($"Search (N={n})", "SentinelSearch (O(N))", () =>
            {
                int found = 0;
                foreach (int id in targetIds) found += SearchAlgorithms.SentinelSearch(searchList, id);
                _sink += found;
            }, n));

            // 3. Nhóm Sắp xếp
            results.Add(MeasureSort($"Sort (N={n})", "MergeSort (O(N log N))", orderArray, SortAlgorithms.MergeSort, n));
            results.Add(MeasureSort($"Sort (N={n})", "QuickSort (O(N log N))", orderArray, SortAlgorithms.QuickSort, n));

            if (n <= 10000)
            {
                results.Add(MeasureSort($"Sort (N={n})", "InsertionSort (O(N^2))", orderArray, SortAlgorithms.InsertionSort, n));
            }

            // 4. Nhóm Cây tìm kiếm (BST cân đối vs BST suy biến vs List.Contains)
            var treeRng = new Random(7);
            int[] treeQueries = new int[QueryCount];
            for (int i = 0; i < QueryCount; i++) treeQueries[i] = treeRng.Next(1, n + 1);

            var shuffleRng = new Random(42);
            var shuffledKeys = Enumerable.Range(1, n).OrderBy(_ => shuffleRng.Next()).ToList();
            var bstBalanced = new BinarySearchTree();
            foreach (int k in shuffledKeys) bstBalanced.Them(k);

            results.Add(MeasureAction($"Tree (N={n})", "BinarySearchTree (O(log N))", () =>
            {
                int hits = 0;
                foreach (int key in treeQueries) if (bstBalanced.TimKiem(key)) hits++;
                _sink += hits;
            }, n));

            var bstDegenerate = new BinarySearchTree();
            for (int k = 1; k <= n; k++) bstDegenerate.Them(k);

            results.Add(MeasureAction($"Tree (N={n})", "BST tăng dần (suy biến O(N))", () =>
            {
                int hits = 0;
                foreach (int key in treeQueries) if (bstDegenerate.TimKiem(key)) hits++;
                _sink += hits;
            }, n));

            var keyList = Enumerable.Range(1, n).ToList();
            results.Add(MeasureAction($"Tree (N={n})", "List.Contains (O(N))", () =>
            {
                int hits = 0;
                foreach (int key in treeQueries) if (keyList.Contains(key)) hits++;
                _sink += hits;
            }, n));
        }

        return results;
    }

    private static BenchmarkMetric MeasureAction(string category, string name, Action action, int size)
    {
        for (int i = 0; i < WarmUpRuns; i++) action();

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long allocBefore = GC.GetAllocatedBytesForCurrentThread();
        action();
        long allocated = GC.GetAllocatedBytesForCurrentThread() - allocBefore;

        double[] times = new double[MeasuredRuns];
        for (int i = 0; i < MeasuredRuns; i++)
        {
            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            times[i] = sw.Elapsed.TotalMilliseconds;
        }
        Array.Sort(times);

        return new BenchmarkMetric
        {
            Category = category,
            AlgorithmName = name,
            DataSize = size,
            ElapsedMs = Math.Round(times[MeasuredRuns / 2], 3),
            MemoryBytes = allocated
        };
    }

    private static BenchmarkMetric MeasureSort(string category, string name, Order[] source, Action<Order[]> sortAction, int size)
    {
        for (int i = 0; i < WarmUpRuns; i++) sortAction((Order[])source.Clone());

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var memCopy = (Order[])source.Clone();
        long allocBefore = GC.GetAllocatedBytesForCurrentThread();
        sortAction(memCopy);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - allocBefore;
        _sink += memCopy.Length;

        double[] times = new double[MeasuredRuns];
        for (int i = 0; i < MeasuredRuns; i++)
        {
            var copy = (Order[])source.Clone();
            var sw = Stopwatch.StartNew();
            sortAction(copy);
            sw.Stop();
            times[i] = sw.Elapsed.TotalMilliseconds;
            _sink += copy.Length;
        }
        Array.Sort(times);

        return new BenchmarkMetric
        {
            Category = category,
            AlgorithmName = name,
            DataSize = size,
            ElapsedMs = Math.Round(times[MeasuredRuns / 2], 3),
            MemoryBytes = allocated
        };
    }
}