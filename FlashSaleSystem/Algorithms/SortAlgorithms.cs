using FlashSaleSystem.Models;

namespace FlashSaleSystem.Algorithms
{
    public class SortAlgorithms
    {
        private static int CompareByVip(Order a, Order b)
        {
            if (a.IsVip == b.IsVip) return 0;
            return a.IsVip ? -1 : 1;
        }

        public static void MergeSort(Order[] arr)
        {
            if (arr == null || arr.Length <= 1) return;

            Order[] temp = new Order[arr.Length];
            MergeSortRecursive(arr, temp, 0, arr.Length - 1);
        }

        private static void MergeSortRecursive(Order[] arr, Order[] temp, int left, int right)
        {
            if (left >= right) return;

            int mid = left + (right - left) / 2;
            MergeSortRecursive(arr, temp, left, mid);
            MergeSortRecursive(arr, temp, mid + 1, right);
            Merge(arr, temp, left, mid, right);
        }

        private static void Merge(Order[] arr, Order[] temp, int left, int mid, int right)
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                if (CompareByVip(arr[i], arr[j]) <= 0)
                {
                    temp[k++] = arr[i++];
                }
                else
                {
                    temp[k++] = arr[j++];
                }
            }

            while (i <= mid)
            {
                temp[k++] = arr[i++];
            }

            while (j <= right)
            {
                temp[k++] = arr[j++];
            }

            for (int idx = left; idx <= right; idx++)
            {
                arr[idx] = temp[idx];
            }
        }

        public static void QuickSort(Order[] arr)
        {
            if (arr == null || arr.Length <= 1) return;

            QuickSortRecursive(arr, 0, arr.Length - 1);
        }

        private static void QuickSortRecursive(Order[] arr, int left, int right)
        {
            if (left >= right) return;

            Order pivot = arr[left + (right - left) / 2];
            int i = left;
            int j = right;

            while (i <= j)
            {
                while (CompareByVip(arr[i], pivot) < 0) i++;
                while (CompareByVip(arr[j], pivot) > 0) j--;

                if (i <= j)
                {
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                    i++;
                    j--;
                }
            }

            if (left < j) QuickSortRecursive(arr, left, j);
            if (i < right) QuickSortRecursive(arr, i, right);
        }

        public static void InsertionSort(Order[] arr)
        {
            if (arr == null || arr.Length <= 1) return;

            for (int i = 1; i < arr.Length; i++)
            {
                Order key = arr[i];
                int j = i - 1;

                while (j >= 0 && CompareByVip(arr[j], key) > 0)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }

                arr[j + 1] = key;
            }
        }
    }
}