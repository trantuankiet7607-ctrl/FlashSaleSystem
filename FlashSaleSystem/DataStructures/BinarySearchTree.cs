using System.Collections.Generic;

namespace FlashSaleSystem.DataStructures;

public class BinarySearchTree
{
    private class Node
    {
        public int Key;
        public Node? Left;
        public Node? Right;

        public Node(int key)
        {
            Key = key;
        }
    }

    private Node? _root;
    public int Count { get; private set; }

    public bool Them(int key)
    {
        if (_root == null)
        {
            _root = new Node(key);
            Count++;
            return true;
        }

        Node current = _root;
        while (true)
        {
            if (key < current.Key)
            {
                if (current.Left == null)
                {
                    current.Left = new Node(key);
                    Count++;
                    return true;
                }
                current = current.Left;
            }
            else if (key > current.Key)
            {
                if (current.Right == null)
                {
                    current.Right = new Node(key);
                    Count++;
                    return true;
                }
                current = current.Right;
            }
            else
            {
                return false;
            }
        }
    }

    public bool TimKiem(int key)
    {
        Node? current = _root;
        while (current != null)
        {
            if (key == current.Key) return true;
            current = key < current.Key ? current.Left : current.Right;
        }
        return false;
    }

    public int ChieuCao()
    {
        if (_root == null) return 0;

        int height = 0;
        var queue = new Queue<Node>();
        queue.Enqueue(_root);

        while (queue.Count > 0)
        {
            height++;
            int levelSize = queue.Count;
            for (int i = 0; i < levelSize; i++)
            {
                Node current = queue.Dequeue();
                if (current.Left != null) queue.Enqueue(current.Left);
                if (current.Right != null) queue.Enqueue(current.Right);
            }
        }

        return height;
    }
}