using FlashSaleSystem.Models;

namespace FlashSaleSystem.DataStructures;

public class HashTableChaining
{
    private List<string>[] buckets;

    public int Count { get; private set; }

    public HashTableChaining(int bucketCount = 16)
    {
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

        int index = GetIndex(key);
        buckets[index].Add(key);
        Count++;

        if (Count > buckets.Length * 0.75)
        {
            Resize();
        }

        return true;
    }

    public bool Contains(string key)
    {
        int index = GetIndex(key);

        foreach (string item in buckets[index])
        {
            if (item == key)
            {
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
        if (products.ContainsKey(order.ProductId))
        {
            Product product = products[order.ProductId];

            if (product.Stock >= order.Quantity)
            {
                product.Stock = product.Stock - order.Quantity;
                return true;
            }
        }

        return false;
    }

    private int GetIndex(string key)
    {
        int hash = key.GetHashCode();
        int positiveHash = hash & 0x7FFFFFFF;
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
                int index = GetIndex(key);
                buckets[index].Add(key);
            }
        }
    }
}
