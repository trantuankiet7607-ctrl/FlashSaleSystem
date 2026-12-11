using FlashSaleSystem.Models;

namespace FlashSaleSystem.Algorithms
{
    public class SearchAlgorithms
    {
        public static int BinarySearch(Order[] sortedArr, int orderId)
        {
            if (sortedArr == null || sortedArr.Length == 0) return -1;

            int left = 0;
            int right = sortedArr.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (sortedArr[mid].OrderId == orderId)
                {
                    return mid;
                }

                if (sortedArr[mid].OrderId < orderId)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return -1;
        }
  
    public static int SentinelSearch(List<Order> list, int orderId)
    {
        if (list.Count == 0)
        {
            return -1;
        }

        list.Add(new Order { OrderId = orderId });

        int i = 0;
        while (list[i].OrderId != orderId)
        {
            i++;
        }

        list.RemoveAt(list.Count - 1);

        if (i < list.Count)
        {
            return i;
        }

        return -1;
    }
}
}