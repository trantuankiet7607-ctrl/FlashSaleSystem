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
            throw new ArgumentOutOfRangeException(nameof(bucketCount));
        }

        buckets = new List<string>[bucketCount];
        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<string>();
        }
    }

    public bool Add(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentException("Key khong duoc rong.", nameof(key));
        }

        if (Contains(key))
        {
            return false;
        }

        int index = GetBucketIndex(key);
        buckets[index].Add(key);
        Count++;

        if ((double)Count / buckets.Length > 0.75)
        {
            Resize();
        }

        return true;
    }

    public bool Contains(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return false;
        }

        int index = GetBucketIndex(key);
        foreach (string item in buckets[index])
        {
            if (item == key)
            {
                return true;
            }
        }

        return false;
    }

    public static bool TryAddUniqueOrder(HashSet<string> usedOrders, string customerId, string productId)
    {
        if (usedOrders == null)
        {
            throw new ArgumentNullException(nameof(usedOrders));
        }

        if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(productId))
        {
            throw new ArgumentException("CustomerId va ProductId khong duoc rong.");
        }

        string key = customerId + "_" + productId;
        return usedOrders.Add(key);
    }

    public static bool TryDeductStock(Dictionary<string, Product> products, Order order)
    {
        if (products == null)
        {
            throw new ArgumentNullException(nameof(products));
        }

        if (order == null)
        {
            throw new ArgumentNullException(nameof(order));
        }

        if (!products.TryGetValue(order.ProductId, out Product? product) || product == null)
        {
            return false;
        }

        if (product.Stock < order.Quantity)
        {
            return false;
        }

        product.Stock -= order.Quantity;
        return true;
    }

    private int GetBucketIndex(string key)
    {
        int hash = key.GetHashCode();
        return (int)((uint)hash % (uint)buckets.Length);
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
                int index = GetBucketIndex(key);
                buckets[index].Add(key);
            }
        }
    }
}
