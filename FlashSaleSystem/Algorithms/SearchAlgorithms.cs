using FlashSaleSystem.Models;

namespace FlashSaleSystem.Algorithms;

public static class SearchAlgorithms
{
    // Tìm đơn hàng trong danh sách bằng phương pháp phần tử lính canh.
    public static int SentinelSearch(List<Order> list, int orderId)
    {
        ArgumentNullException.ThrowIfNull(list);

        if (list.Count == 0)
        {
            return -1;
        }

        // Thêm một phần tử có OrderId cần tìm vào cuối danh sách.
        list.Add(new Order { OrderId = orderId });

        int i = 0;
        while (list[i].OrderId != orderId)
        {
            i++;
        }

        // Xóa phần tử chặn trước khi trả kết quả.
        list.RemoveAt(list.Count - 1);

        // i nằm trong phạm vi danh sách gốc thì đã tìm thấy.
        if (i < list.Count)
        {
            return i;
        }

        return -1;
    }
}
