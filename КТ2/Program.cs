using System;

// КТ 2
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

    public void Insert(T value)
    {
        Root = InsertRec(Root, value);
    }

    private Node<T> InsertRec(Node<T> root, T value)
    {
        if (root == null) return new Node<T>(value);
        if (value.CompareTo(root.Value) < 0)
            root.Left = InsertRec(root.Left, value);
        else if (value.CompareTo(root.Value) > 0)
            root.Right = InsertRec(root.Right, value);
        return root;
    }

    public bool Find(T value)
    {
        Node<T> current = Root;
        while (current != null)
        {
            if (value.CompareTo(current.Value) == 0) return true;
            if (value.CompareTo(current.Value) < 0) current = current.Left;
            else current = current.Right;
        }
        return false;
    }

    public void Delete(T value)
    {
        Root = DeleteRec(Root, value);
    }

    private Node<T> DeleteRec(Node<T> root, T value)
    {
        if (root == null) return root;
        if (value.CompareTo(root.Value) < 0) root.Left = DeleteRec(root.Left, value);
        else if (value.CompareTo(root.Value) > 0) root.Right = DeleteRec(root.Right, value);
        else
        {
            if (root.Left == null) return root.Right;
            if (root.Right == null) return root.Left;
            Node<T> min = FindMin(root.Right);
            root.Value = min.Value;
            root.Right = DeleteRec(root.Right, min.Value);
        }
        return root;
    }

    private Node<T> FindMin(Node<T> node)
    {
        while (node.Left != null) node = node.Left;
        return node;
    }
}

public class Program
{
    public static void Main()
    {
        BinaryTree<int> tree = new BinaryTree<int>();
        tree.Insert(10);
        tree.Insert(5);
        tree.Insert(15);
        tree.Insert(12);

        Console.WriteLine(tree.Find(5));
        Console.WriteLine(tree.Find(7));

        tree.Delete(5);
        Console.WriteLine(tree.Find(5));
    }
}