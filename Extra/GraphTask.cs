class GraphTask
{
    public static List<int> ShortestPath(List<int>[] graph, int start, int finish)
    {
        if (start < 0 || start >= graph.Length || finish < 0 || finish >= graph.Length) throw new ArgumentOutOfRangeException("Неверный номер вершины.");
        Queue<int> queue = new Queue<int>(); bool[] visited = new bool[graph.Length]; int[] previous = new int[graph.Length];
        Array.Fill(previous, -1); visited[start] = true; queue.Enqueue(start);
        while (queue.Count > 0)
        {
            int vertex = queue.Dequeue(); if (vertex == finish) break;
            foreach (int neighbor in graph[vertex])
            {
                if (!visited[neighbor]) { visited[neighbor] = true; previous[neighbor] = vertex; queue.Enqueue(neighbor); }
            }
        }
        List<int> path = new List<int>();
        if (!visited[finish]) return path;
        for (int vertex = finish; vertex != -1; vertex = previous[vertex]) path.Add(vertex);
        path.Reverse(); return path;
    }
    public static void Run()
    {
        Console.WriteLine("Задача 4. Кратчайший путь в невзвешенном графе с помощью поиска в ширину. Ввод не требуется.");
        List<int>[] graph = { new List<int> { 1, 2 }, new List<int> { 0, 3 }, new List<int> { 0, 3, 4 }, new List<int> { 1, 2, 4 }, new List<int> { 2, 3 } };
        List<int> path = ShortestPath(graph, 0, 4);
        Console.WriteLine(path.Count == 0 ? "Путь не найден." : "Кратчайший путь от 0 до 4: " + string.Join(" → ", path));
    }
}
