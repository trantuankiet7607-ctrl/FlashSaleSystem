using FlashSaleSystem.Models;

namespace FlashSaleSystem.Algorithms;

public static partial class SearchAlgorithms
{
    public static int SentinelSearch(List<Order> list, int orderId)
    {
        ArgumentNullException.ThrowIfNull(list);

        if (list.Count == 0)
        {
            return -1;
        }

        List<Order> searchList = new(list.Count + 1);
        searchList.AddRange(list);

        Order sentinel = new() { OrderId = orderId };
        searchList.Add(sentinel);

        int i = 0;
        while (searchList[i].OrderId != orderId)
        {
            i++;
        }

        if (i >= list.Count)
        {
            return -1;
        }

        return i;
    }
}
