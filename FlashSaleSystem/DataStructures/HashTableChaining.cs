using FlashSaleSystem.Models;

namespace FlashSaleSystem.DataStructures;

public class HashTableChaining
{
    private List<string>[] buckets;

    public int Count { get; private set; }

    public HashTableChaining(int bucketCount = 16)
    {
        if (bucketCount <= 0)
        {
            bucketCount = 16;
        }

        buckets = new List<string>[bucketCount];

        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<string>();
        }
    }

    public bool Add(string key)
    {
        if (Contains(key))
        {
            return false;
        }

        int viTri = GetBucketIndex(key);
        buckets[viTri].Add(key);
        Count++;

        if (Count > buckets.Length * 0.75)
        {
            Resize();
        }

        return true;
    }

    public bool Contains(string key)
    {
        int viTri = GetBucketIndex(key);

        foreach (string savedKey in buckets[viTri])
        {
            if (savedKey == key)
            {
                return true;
            }
        }

        return false;
    }

    public bool Remove(string key)
    {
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

    public static bool AddUniqueOrder(HashSet<string> usedOrders, Order order)
    {
        string key = order.CustomerId + "_" + order.ProductId;
        return usedOrders.Add(key);
    }

    public static bool DeductStock(Dictionary<string, Product> products, Order order)
    {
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
        buckets = new List<string>[oldBuckets.Length * 2];

        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<string>();
        }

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
