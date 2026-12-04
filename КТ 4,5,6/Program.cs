using System;
using System.Collections.Generic;

// КТ 4
public class MinHeap<T> where T : IComparable<T>
{
    private List<T> items = new List<T>();

    public void Insert(T item)
    {
        items.Add(item);
        int i = items.Count - 1;
        while (i > 0 && items[(i - 1) / 2].CompareTo(items[i]) > 0)
        {
            T temp = items[i];
            items[i] = items[(i - 1) / 2];
            items[(i - 1) / 2] = temp;
            i = (i - 1) / 2;
        }
    }

    public T Pop()
    {
        if (items.Count == 0) throw new InvalidOperationException("Empty heap");
        T result = items[0];
        items[0] = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        Heapify(0);
        return result;
    }

    public T Peak()
    {
        if (items.Count == 0) throw new InvalidOperationException("Empty heap");
        return items[0];
    }

    private void Heapify(int i)
    {
        int left = 2 * i + 1;
        int right = 2 * i + 2;
        int smallest = i;
        
        if (left < items.Count && items[left].CompareTo(items[smallest]) < 0) smallest = left;
        if (right < items.Count && items[right].CompareTo(items[smallest]) < 0) smallest = right;
        
        if (smallest != i)
        {
            T temp = items[i];
            items[i] = items[smallest];
            items[smallest] = temp;
            Heapify(smallest);
        }
    }

    // КТ 5
    public static MinHeap<T> GetHeap(T[] array)
    {
        MinHeap<T> heap = new MinHeap<T>();
        foreach (var item in array)
        {
            heap.Insert(item);
        }
        return heap;
    }
}

public class MaxHeap<T> where T : IComparable<T>
{
    private List<T> items = new List<T>();

    public void Insert(T item)
    {
        items.Add(item);
        int i = items.Count - 1;
        while (i > 0 && items[(i - 1) / 2].CompareTo(items[i]) < 0)
        {
            T temp = items[i];
            items[i] = items[(i - 1) / 2];
            items[(i - 1) / 2] = temp;
            i = (i - 1) / 2;
        }
    }

    public T Pop()
    {
        if (items.Count == 0) throw new InvalidOperationException("Empty heap");
        T result = items[0];
        items[0] = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        Heapify(0);
        return result;
    }

    public T Peak()
    {
        if (items.Count == 0) throw new InvalidOperationException("Empty heap");
        return items[0];
    }

    private void Heapify(int i)
    {
        int left = 2 * i + 1;
        int right = 2 * i + 2;
        int largest = i;
        
        if (left < items.Count && items[left].CompareTo(items[largest]) > 0) largest = left;
        if (right < items.Count && items[right].CompareTo(items[largest]) > 0) largest = right;
        
        if (largest != i)
        {
            T temp = items[i];
            items[i] = items[largest];
            items[largest] = temp;
            Heapify(largest);
        }
    }

    // КТ 5
    public static MaxHeap<T> GetHeap(T[] array)
    {
        MaxHeap<T> heap = new MaxHeap<T>();
        foreach (var item in array)
        {
            heap.Insert(item);
        }
        return heap;
    }
}

// КТ 6
public class PriorityQueue<T> where T : IComparable<T>
{
    private MinHeap<T> heap = new MinHeap<T>();

    public void Enqueue(T item)
    {
        heap.Insert(item);
    }

    public T Dequeue()
    {
        return heap.Pop();
    }

    public T Peek()
    {
        return heap.Peak();
    }
}

public class Program
{
    public static void Main()
    {
        // Проверка КТ 4
        MinHeap<int> minHeap = new MinHeap<int>();
        minHeap.Insert(15);
        minHeap.Insert(5);
        minHeap.Insert(10);
        Console.WriteLine("Min Peak: " + minHeap.Peak());
        
        MaxHeap<int> maxHeap = new MaxHeap<int>();
        maxHeap.Insert(15);
        maxHeap.Insert(5);
        maxHeap.Insert(10);
        Console.WriteLine("Max Peak: " + maxHeap.Peak());

        // Проверка КТ 5
        int[] arr = { 20, 3, 8, 1 };
        MinHeap<int> heapFromArray = MinHeap<int>.GetHeap(arr);
        Console.WriteLine("Peak from GetHeap: " + heapFromArray.Peak());

        // Проверка КТ 6
        PriorityQueue<string> queue = new PriorityQueue<string>();
        queue.Enqueue("Задача C");
        queue.Enqueue("Задача A");
        queue.Enqueue("Задача B");
        
        Console.WriteLine("Priority Queue Dequeue: " + queue.Dequeue()); // Выведет "Задача A"
    }
}