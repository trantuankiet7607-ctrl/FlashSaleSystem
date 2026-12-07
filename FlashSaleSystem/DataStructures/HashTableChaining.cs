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
