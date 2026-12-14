using System;
using System.Collections.Generic;

namespace FlashSaleSystem.DataStructures;

public class CircularQueue<T>
{
    private T[] data;
    private int head;
    private int tail;
    private int count;

    public CircularQueue(int capacity)
    {
        if (capacity < 1) capacity = 1;
        data = new T[capacity];
        head = 0;
        tail = 0;
        count = 0;
    }

    public int Count => count;
    public bool IsEmpty => count == 0;
    public int Capacity => data.Length;

    public void Enqueue(T item)
    {
        if (count == data.Length)
        {
            Resize();
        }

        data[tail] = item;
        tail = (tail + 1) % data.Length;
        count++;
    }

    public T Dequeue()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Hàng đợi rỗng.");
        }

        T item = data[head];
        data[head] = default!; // Giải phóng tham chiếu để GC thu hồi
        head = (head + 1) % data.Length;
        count--;
        return item;
    }

    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Hàng đợi rỗng.");
        }
        return data[head];
    }

    private void Resize()
    {
        T[] newData = new T[data.Length * 2];
        for (int i = 0; i < count; i++)
        {
            newData[i] = data[(head + i) % data.Length];
        }
        data = newData;
        head = 0;
        tail = count;
    }
}

// Lớp đối chứng dùng List<T> với RemoveAt(0) tốn O(N)
public class ListQueue<T>
{
    private readonly List<T> items = new List<T>();

    public int Count => items.Count;
    public bool IsEmpty => items.Count == 0;

    public void Enqueue(T item) => items.Add(item);

    public T Dequeue()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Hàng đợi rỗng.");
        }
        T item = items[0];
        items.RemoveAt(0);
        return item;
    }

    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Hàng đợi rỗng.");
        }
        return items[0];
    }
}