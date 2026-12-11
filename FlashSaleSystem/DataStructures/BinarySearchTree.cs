using System.Collections.Generic;

namespace FlashSaleSystem.DataStructures
{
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

        public void Them(int key)
        {
            if (_root == null)
            {
                _root = new Node(key);
                return;
            }

            Node current = _root;
            while (true)
            {
                if (key < current.Key)
                {
                    if (current.Left == null)
                    {
                        current.Left = new Node(key);
                        return;
                    }
                    current = current.Left;
                }
                else if (key > current.Key)
                {
                    if (current.Right == null)
                    {
                        current.Right = new Node(key);
                        return;
                    }
                    current = current.Right;
                }
                else
                {
                    return;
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

            int maxHeight = 0;
            var stack = new Stack<(Node Node, int Depth)>();
            stack.Push((_root, 1));

            while (stack.Count > 0)
            {
                var (current, depth) = stack.Pop();
                if (depth > maxHeight)
                {
                    maxHeight = depth;
                }

                if (current.Left != null)
                {
                    stack.Push((current.Left, depth + 1));
                }

                if (current.Right != null)
                {
                    stack.Push((current.Right, depth + 1));
                }
            }

            return maxHeight;
        }
    }
}