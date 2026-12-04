using System;

// КТ 1
public class Node<T> where T : IComparable<T>
{
    public T Value;
    public Node<T> Left;
    public Node<T> Right;

    public Node(T value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

public class BinaryTree<T> where T : IComparable<T>
{
    public Node<T> Root;

    public void PreorderTraversal(Node<T> node)
    {
        if (node == null) return;
        Console.Write(node.Value + " ");
        PreorderTraversal(node.Left);
        PreorderTraversal(node.Right);
    }

    public void PostorderTraversal(Node<T> node)
    {
        if (node == null) return;
        PostorderTraversal(node.Left);
        PostorderTraversal(node.Right);
        Console.Write(node.Value + " ");
    }

    public void InorderTraversal(Node<T> node)
    {
        if (node == null) return;
        InorderTraversal(node.Left);
        Console.Write(node.Value + " ");
        InorderTraversal(node.Right);
    }
}

public class Program
{
    public static void Main()
    {
        BinaryTree<int> tree = new BinaryTree<int>();
        tree.Root = new Node<int>(10);
        tree.Root.Left = new Node<int>(5);
        tree.Root.Right = new Node<int>(15);
        tree.Root.Left.Left = new Node<int>(3);
        tree.Root.Left.Right = new Node<int>(7);

        tree.PreorderTraversal(tree.Root);
        Console.WriteLine();

        tree.PostorderTraversal(tree.Root);
        Console.WriteLine();

        tree.InorderTraversal(tree.Root);
        Console.WriteLine();
    }
}