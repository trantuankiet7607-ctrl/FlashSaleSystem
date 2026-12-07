using FlashSaleSystem.Models;

namespace FlashSaleSystem.Algorithms;

public static partial class SearchAlgorithms
{
    public static int SentinelSearch(List<Order> list, int orderId)
    {
        if (list == null || list.Count == 0)
        {
            return -1;
        }

        List<Order> temp = new List<Order>(list);
        temp.Add(new Order { OrderId = orderId });

        int i = 0;
        while (temp[i].OrderId != orderId)
        {
            i++;
        }

        if (i == list.Count)
        {
            return -1;
        }

        return i;
    }
}
