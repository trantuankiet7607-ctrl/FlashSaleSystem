using System;
using System.Collections.Generic;

namespace FlashSaleSystem.DataStructures;

// Hàng đợi vòng tự viết bằng mảng. Quy tắc FIFO: vào trước, ra trước.
// Enqueue / Dequeue / Peek đều O(1).
public class CircularQueue<T>
{
    private T[] data;     // mảng chứa các phần tử
    private int head;     // vị trí phần tử đầu hàng (sẽ ra trước)
    private int tail;     // vị trí ô trống tiếp theo để thêm vào
    private int count;    // số phần tử đang có

    public CircularQueue(int capacity)
    {
        if (capacity < 1)
        {
            capacity = 1;
        }
        data = new T[capacity];
        head = 0;
        tail = 0;
        count = 0;
    }

    public int Count
    {
        get { return count; }
    }

    public bool IsEmpty
    {
        get { return count == 0; }
    }

    // Thêm vào cuối hàng
    public void Enqueue(T item)
    {
        // Mảng đầy thì mở rộng trước khi thêm
        if (count == data.Length)
        {
            Resize();
        }

        data[tail] = item;
        // % data.Length giúp tail quay về 0 khi chạm cuối mảng (tạo thành vòng tròn)
        tail = (tail + 1) % data.Length;
        count++;
    }

    // Lấy phần tử đầu hàng ra và xoá khỏi hàng
    public T Dequeue()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Hàng đợi rỗng.");
        }

        T item = data[head];
        head = (head + 1) % data.Length;
        count--;
        return item;
    }

    // Xem phần tử đầu hàng nhưng không xoá
    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Hàng đợi rỗng.");
        }
        return data[head];
    }

    // Nhân đôi kích thước mảng khi đầy.
    // Phải copy theo thứ tự FIFO, bắt đầu từ head, rồi đặt lại head = 0.
    // Ví dụ: sức chứa 4, head = 2, mảng [C, D, A, B]
    //        => mảng mới [A, B, C, D, _, _, _, _], head = 0, tail = 4
    private void Resize()
    {
        T[] newData = new T[data.Length * 2];

        for (int i = 0; i < count; i++)
        {
            int oldIndex = (head + i) % data.Length;
            newData[i] = data[oldIndex];
        }

        data = newData;
        head = 0;
        tail = count;
    }
}

// Bản đối chứng: hàng đợi dùng List, lấy ra bằng RemoveAt(0).
// RemoveAt(0) phải dồn toàn bộ phần tử lên 1 ô nên O(n) => chậm khi dữ liệu lớn.
public class ListQueue<T>
{
    private List<T> list = new List<T>();

    public int Count
    {
        get { return list.Count; }
    }

    public bool IsEmpty
    {
        get { return list.Count == 0; }
    }

    public void Enqueue(T item)
    {
        list.Add(item);
    }

    public T Dequeue()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Hàng đợi rỗng.");
        }

        T item = list[0];
        list.RemoveAt(0);   // O(n): dồn mọi phần tử lên 1 vị trí
        return item;
    }

    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Hàng đợi rỗng.");
        }
        return list[0];
    }
}


