using FlashSaleSystem.Models;

namespace FlashSaleSystem.DataStructures;

// Bảng băm móc xích lưu các khóa đơn hàng kiểu chuỗi.
public class HashTableChaining
{
    private List<string>[] buckets;

    // Số khóa hiện có trong bảng băm.
    public int Count { get; private set; }

    public HashTableChaining(int bucketCount = 16)
    {
        if (bucketCount < 1)
        {
            bucketCount = 16;
        }

        buckets = new List<string>[bucketCount];

        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<string>();
        }
    }

    // Thêm khóa mới. Trả về false nếu khóa đã tồn tại.
    public bool Add(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (Contains(key))
        {
            return false;
        }

        int viTri = GetBucketIndex(key);
        buckets[viTri].Add(key);
        Count++;

        // Khi bảng quá tải, mở rộng để giảm xung đột.
        if (Count > buckets.Length * 0.75)
        {
            Resize();
        }

        return true;
    }

    // Kiểm tra khóa có trong bảng băm hay không.
    public bool Contains(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        int viTri = GetBucketIndex(key);

        foreach (string storedKey in buckets[viTri])
        {
            if (storedKey == key)
            {
                return true;
            }
        }

        return false;
    }

    // Xóa khóa khỏi bảng băm.
    public bool Remove(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        int viTri = GetBucketIndex(key);

        for (int i = 0; i < buckets[viTri].Count; i++)
        {
            if (buckets[viTri][i] == key)
            {
                buckets[viTri].RemoveAt(i);
                Count--;
                return true;
            }
        }

        return false;
    }

    // Tạo khóa trùng đơn: "CustomerId_ProductId".
    // false nghĩa là khách đã đặt sản phẩm này rồi, lý do: "Trung don".
    public static bool AddUniqueOrder(HashSet<string> usedOrders, Order order)
    {
        ArgumentNullException.ThrowIfNull(usedOrders);
        ArgumentNullException.ThrowIfNull(order);

        string key = order.CustomerId + "_" + order.ProductId;
        return usedOrders.Add(key);
    }

    // Trừ tồn kho của một sản phẩm.
    // false nghĩa là sản phẩm không tồn tại hoặc không đủ hàng, lý do: "Het hang".
    public static bool DeductStock(Dictionary<string, Product> products, Order order)
    {
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(order);

        if (!products.TryGetValue(order.ProductId, out Product? product))
        {
            return false;
        }

        if (order.Quantity <= 0 || product.Stock < order.Quantity)
        {
            return false;
        }

        product.Stock -= order.Quantity;
        return true;
    }

    private int GetBucketIndex(string key)
    {
        int hashCode = key.GetHashCode();
        int positiveHash = hashCode & 0x7FFFFFFF;
        return positiveHash % buckets.Length;
    }

    private void Resize()
    {
        List<string>[] oldBuckets = buckets;

        // Tăng gấp đôi số bucket.
        buckets = new List<string>[oldBuckets.Length * 2];

        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<string>();
        }

        // Đưa lại từng khóa vào bucket mới bằng hàm băm mới.
        foreach (List<string> bucket in oldBuckets)
        {
            foreach (string key in bucket)
            {
                int viTri = GetBucketIndex(key);
                buckets[viTri].Add(key);
            }
        }
    }
}
