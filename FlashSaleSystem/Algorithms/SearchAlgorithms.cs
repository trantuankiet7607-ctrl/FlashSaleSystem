using FlashSaleSystem.Models;

namespace FlashSaleSystem.Algorithms;

public static partial class SearchAlgorithms
{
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
