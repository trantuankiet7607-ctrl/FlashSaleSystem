using System.Collections.Generic;
using FlashSaleSystem.Models;

namespace FlashSaleSystem.Algorithms;

public static class SearchAlgorithms
{
    private static readonly Order _sentinelOrder = new Order();

    public static int BinarySearch(int[] arr, int target)
    {
        if (arr == null || arr.Length == 0) return -1;

        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if (arr[mid] == target) return mid;
            if (arr[mid] < target) left = mid + 1;
            else right = mid - 1;
        }

        return -1;
    }

    public static int BinarySearch(Order[] arr, int targetOrderId)
    {
        if (arr == null || arr.Length == 0) return -1;

        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if (arr[mid].OrderId == targetOrderId) return mid;
            if (arr[mid].OrderId < targetOrderId) left = mid + 1;
            else right = mid - 1;
        }

        return -1;
    }

    // Tìm kiếm lính canh tại chỗ: O(N) thời gian, O(1) bộ nhớ phụ
    public static int SentinelSearch(int[] arr, int target)
    {
        if (arr == null || arr.Length == 0) return -1;

        int n = arr.Length;
        int last = arr[n - 1];
        arr[n - 1] = target;

        int i = 0;
        try
        {
            while (arr[i] != target) i++;
        }
        finally
        {
            arr[n - 1] = last;
        }

        if (i < n - 1 || last == target) return i;
        return -1;
    }

    public static int SentinelSearch(List<Order> list, int targetOrderId)
    {
        if (list == null || list.Count == 0) return -1;

        int n = list.Count;
        Order last = list[n - 1];
        _sentinelOrder.OrderId = targetOrderId;
        list[n - 1] = _sentinelOrder;

        int i = 0;
        try
        {
            while (list[i].OrderId != targetOrderId) i++;
        }
        finally
        {
            list[n - 1] = last;
        }

        if (i < n - 1 || last.OrderId == targetOrderId) return i;
        return -1;
    }
}