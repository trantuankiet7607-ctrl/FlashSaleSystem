using System.Collections.Generic;

namespace FlashSaleSystem.DataStructures;

public class HashTableChaining
{
    private List<string>[] buckets;

    public int Count { get; private set; }
    public int BucketCount => buckets.Length;

    public HashTableChaining(int bucketCount = 16)
    {
        if (bucketCount <= 0) bucketCount = 16;
        buckets = CreateBuckets(bucketCount);
    }

    public bool Add(string key)
    {
        if (key == null) return false;

        int idx = GetBucketIndex(key);
        if (buckets[idx].Contains(key)) return false;

        buckets[idx].Add(key);
        Count++;

        if (Count > buckets.Length * 0.75)
        {
            Resize();
        }

        return true;
    }

    public bool Contains(string key)
    {
        if (key == null) return false;
        return buckets[GetBucketIndex(key)].Contains(key);
    }

    public bool Remove(string key)
    {
        if (key == null) return false;

        int idx = GetBucketIndex(key);
        if (buckets[idx].Remove(key))
        {
            Count--;
            return true;
        }
        return false;
    }

    private int GetBucketIndex(string key)
    {
        // Bỏ bit dấu âm của mã băm 32-bit để chỉ số luôn không âm
        return (key.GetHashCode() & 0x7FFFFFFF) % buckets.Length;
    }

    private static List<string>[] CreateBuckets(int size)
    {
        var result = new List<string>[size];
        for (int i = 0; i < size; i++)
        {
            result[i] = new List<string>();
        }
        return result;
    }

    private void Resize()
    {
        List<string>[] oldBuckets = buckets;
        buckets = CreateBuckets(oldBuckets.Length * 2);

        foreach (List<string> bucket in oldBuckets)
        {
            foreach (string key in bucket)
            {
                buckets[GetBucketIndex(key)].Add(key);
            }
        }
    }
}