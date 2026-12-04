using System;

// КТ 7
public class HashTable
{
    private int[] keys;
    private string[] values;
    private int size;
    private int count;

    public HashTable(int capacity)
    {
        size = capacity;
        keys = new int[size];
        values = new string[size];
        count = 0;
        
        for (int i = 0; i < size; i++)
        {
            keys[i] = -1; // -1 значит, что ячейка пустая
        }
    }

    private int Hash(int key)
    {
        return Math.Abs(key) % size;
    }

    public void Insert(int key, string value)
    {
        if (count >= size) return;
        
        int index = Hash(key);
        
        while (keys[index] != -1 && keys[index] != -2)
        {
            if (keys[index] == key)
            {
                values[index] = value;
                return;
            }
            index = (index + 1) % size;
        }
        
        keys[index] = key;
        values[index] = value;
        count++;
    }

    public bool Contains(int key)
    {
        int index = Hash(key);
        int start = index;
        
        while (keys[index] != -1)
        {
            if (keys[index] == key) return true;
            index = (index + 1) % size;
            if (index == start) break;
        }
        return false;
    }

    public void Delete(int key)
    {
        int index = Hash(key);
        int start = index;
        
        while (keys[index] != -1)
        {
            if (keys[index] == key)
            {
                keys[index] = -2; // -2 значит, что элемент удален
                values[index] = null;
                count--;
                return;
            }
            index = (index + 1) % size;
            if (index == start) break;
        }
    }

    public void Print()
    {
        for (int i = 0; i < size; i++)
        {
            if (keys[i] == -1)
            {
                Console.WriteLine(i + ": [пусто]");
            }
            else if (keys[i] == -2)
            {
                Console.WriteLine(i + ": [удалено]");
            }
            else
            {
                Console.WriteLine(i + ": " + keys[i] + " -> " + values[i]);
            }
        }
    }
}

public class Program
{
    public static void Main()
    {
        HashTable table = new HashTable(5);
        table.Insert(1, "Один");
        table.Insert(2, "Два");
        table.Insert(6, "Шесть"); // Коллизия с 1 (6 % 5 = 1)
        
        Console.WriteLine(table.Contains(6)); // True
        table.Delete(2);
        Console.WriteLine(table.Contains(2)); // False
        
        table.Print();
    }
}