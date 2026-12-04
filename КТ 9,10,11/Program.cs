using System;
using System.Collections.Generic;

// КТ 9, 10, 11
public class Graph
{
    private int vertices;
    private List<int>[] adj;

    public Graph(int v)
    {
        vertices = v;
        adj = new List<int>[v];
        for (int i = 0; i < v; i++)
        {
            adj[i] = new List<int>();
        }
    }

    public void AddEdge(int u, int v)
    {
        adj[u].Add(v);
        adj[v].Add(u);
    }

    public void AddDirectedEdge(int u, int v)
    {
        adj[u].Add(v);
    }

    // КТ 9
    public void BFS(int start)
    {
        bool[] visited = new bool[vertices];
        Queue<int> queue = new Queue<int>();
        visited[start] = true;
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int v = queue.Dequeue();
            Console.Write(v + " ");

            foreach (int neighbor in adj[v])
            {
                if (!visited[neighbor])
                {
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
        }
        Console.WriteLine();
    }

    public void DFS(int start)
    {
        bool[] visited = new bool[vertices];
        DFSRec(start, visited);
        Console.WriteLine();
    }

    private void DFSRec(int v, bool[] visited)
    {
        visited[v] = true;
        Console.Write(v + " ");

        foreach (int neighbor in adj[v])
        {
            if (!visited[neighbor])
            {
                DFSRec(neighbor, visited);
            }
        }
    }

    // КТ 10
    public void TopologicalSort()
    {
        bool[] visited = new bool[vertices];
        Stack<int> stack = new Stack<int>();

        for (int i = 0; i < vertices; i++)
        {
            if (!visited[i])
            {
                TopSortRec(i, visited, stack);
            }
        }

        while (stack.Count > 0)
        {
            Console.Write(stack.Pop() + " ");
        }
        Console.WriteLine();
    }

    private void TopSortRec(int v, bool[] visited, Stack<int> stack)
    {
        visited[v] = true;

        foreach (int neighbor in adj[v])
        {
            if (!visited[neighbor])
            {
                TopSortRec(neighbor, visited, stack);
            }
        }
        stack.Push(v);
    }

    // КТ 11
    public void Dijkstra(int[,] graph, int src)
    {
        int[] dist = new int[vertices];
        bool[] sptSet = new bool[vertices];

        for (int i = 0; i < vertices; i++)
        {
            dist[i] = int.MaxValue;
            sptSet[i] = false;
        }

        dist[src] = 0;

        for (int count = 0; count < vertices - 1; count++)
        {
            int u = MinDistance(dist, sptSet);
            sptSet[u] = true;

            for (int v = 0; v < vertices; v++)
            {
                if (!sptSet[v] && graph[u, v] != 0 && dist[u] != int.MaxValue && dist[u] + graph[u, v] < dist[v])
                {
                    dist[v] = dist[u] + graph[u, v];
                }
            }
        }

        for (int i = 0; i < vertices; i++)
        {
            Console.WriteLine(i + " -> " + dist[i]);
        }
    }

    private int MinDistance(int[] dist, bool[] sptSet)
    {
        int min = int.MaxValue;
        int minIndex = -1;

        for (int v = 0; v < vertices; v++)
        {
            if (!sptSet[v] && dist[v] <= min)
            {
                min = dist[v];
                minIndex = v;
            }
        }
        return minIndex;
    }
}

public class Program
{
    public static void Main()
    {
        Graph g = new Graph(5);
        g.AddEdge(0, 1);
        g.AddEdge(0, 2);
        g.AddEdge(1, 3);
        g.AddEdge(2, 4);

        Console.Write("BFS: ");
        g.BFS(0);
        Console.Write("DFS: ");
        g.DFS(0);

        Graph dag = new Graph(4);
        dag.AddDirectedEdge(0, 1);
        dag.AddDirectedEdge(0, 2);
        dag.AddDirectedEdge(1, 3);
        dag.AddDirectedEdge(2, 3);
        
        Console.Write("Topological Sort: ");
        dag.TopologicalSort();

        int[,] matrix = { 
            { 0, 4, 0, 0, 0 }, 
            { 4, 0, 8, 0, 0 }, 
            { 0, 8, 0, 7, 0 }, 
            { 0, 0, 7, 0, 9 }, 
            { 0, 0, 0, 9, 0 } 
        };
        
        Console.WriteLine("Dijkstra distances:");
        g.Dijkstra(matrix, 0);
    }
}