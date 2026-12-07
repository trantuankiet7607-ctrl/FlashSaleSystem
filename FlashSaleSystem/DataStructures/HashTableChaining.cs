namespace FlashSaleSystem.DataStructures;

/// <summary>
/// Bảng băm dạng danh sách móc để phát hiện đơn trùng.
/// Khóa mặc định là chuỗi CustomerId_ProductId.
/// </summary>
public class HashTableChaining
{
    private LinkedList<string>[] _buckets;
    private readonly double _loadFactorLimit = 0.75;

    public int Count { get; private set; }

    public HashTableChaining(int bucketCount = 16)
    {
        if (bucketCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bucketCount));
        }

        _buckets = new LinkedList<string>[bucketCount];
        for (int i = 0; i < _buckets.Length; i++)
        {
            _buckets[i] = new LinkedList<string>();
        }
    }

    public bool Add(string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        if (Contains(key))
        {
            return false;
        }

        int bucketIndex = GetBucketIndex(key);
        _buckets[bucketIndex].AddLast(key);
        Count++;

        if ((double)Count / _buckets.Length > _loadFactorLimit)
        {
            Resize();
        }

        return true;
    }

    public bool Contains(string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        int bucketIndex = GetBucketIndex(key);
        foreach (string existingKey in _buckets[bucketIndex])
        {
            if (string.Equals(existingKey, key, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private int GetBucketIndex(string key)
    {
        int hash = key.GetHashCode();
        return (int)((uint)hash % (uint)_buckets.Length);
    }

    private void Resize()
    {
        LinkedList<string>[] oldBuckets = _buckets;
        LinkedList<string>[] newBuckets = new LinkedList<string>[oldBuckets.Length * 2];

        for (int i = 0; i < newBuckets.Length; i++)
        {
            newBuckets[i] = new LinkedList<string>();
        }

        foreach (LinkedList<string> bucket in oldBuckets)
        {
            foreach (string key in bucket)
            {
                int hash = key.GetHashCode();
                int bucketIndex = (int)((uint)hash % (uint)newBuckets.Length);
                newBuckets[bucketIndex].AddLast(key);
            }
        }

        _buckets = newBuckets;
    }
}
