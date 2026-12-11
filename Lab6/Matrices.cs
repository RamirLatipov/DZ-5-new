class Matrices
{
    public static void Print(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++) Console.Write(matrix[i, j] + "\t");
            Console.WriteLine();
        }
    }
    public static int[,] Multiply(int[,] a, int[,] b)
    {
        if (a.GetLength(1) != b.GetLength(0)) throw new ArgumentException("Число столбцов первой матрицы должно равняться числу строк второй.");
        int[,] result = new int[a.GetLength(0), b.GetLength(1)];
        for (int i = 0; i < result.GetLength(0); i++)
            for (int j = 0; j < result.GetLength(1); j++)
                for (int k = 0; k < a.GetLength(1); k++) result[i, j] += a[i, k] * b[k, j];
        return result;
    }
    public static void PrintLinked(LinkedList<LinkedList<int>> matrix)
    {
        foreach (LinkedList<int> row in matrix) { foreach (int value in row) Console.Write(value + "\t"); Console.WriteLine(); }
    }
    public static LinkedList<LinkedList<int>> MultiplyLinked(LinkedList<LinkedList<int>> a, LinkedList<LinkedList<int>> b)
    {
        if (a.Count == 0 || b.Count == 0 || a.First!.Value.Count == 0 || b.First!.Value.Count == 0) throw new ArgumentException("Матрицы не должны быть пустыми.");
        int columnsA = a.First.Value.Count, columnsB = b.First.Value.Count;
        foreach (LinkedList<int> row in a) if (row.Count != columnsA) throw new ArgumentException("Строки первой матрицы разной длины.");
        foreach (LinkedList<int> row in b) if (row.Count != columnsB) throw new ArgumentException("Строки второй матрицы разной длины.");
        if (columnsA != b.Count) throw new ArgumentException("Размеры матриц несовместимы.");
        LinkedList<LinkedList<int>> result = new LinkedList<LinkedList<int>>();
        foreach (LinkedList<int> row in a)
        {
            LinkedList<int> resultRow = new LinkedList<int>();
            for (int column = 0; column < columnsB; column++)
            {
                int sum = 0; LinkedListNode<int>? item = row.First;
                foreach (LinkedList<int> rowB in b) { sum += item!.Value * rowB.ElementAt(column); item = item.Next; }
                resultRow.AddLast(sum);
            }
            result.AddLast(resultRow);
        }
        return result;
    }
    public static void RunArray()
    {
        Console.WriteLine("Упражнение 6.2. Умножение матриц. Ввод не требуется.");
        int[,] a = { { 1, 2, 3 }, { 4, 5, 6 } }, b = { { 1, 2 }, { 3, 4 }, { 5, 6 } };
        Console.WriteLine("Первая:"); Print(a); Console.WriteLine("Вторая:"); Print(b); Console.WriteLine("Результат:"); Print(Multiply(a, b));
    }
    public static void RunLinked()
    {
        Console.WriteLine("Домашнее задание 6.2. Умножение матриц на LinkedList. Ввод не требуется.");
        LinkedList<LinkedList<int>> a = new LinkedList<LinkedList<int>>(), b = new LinkedList<LinkedList<int>>();
        a.AddLast(new LinkedList<int>(new[] { 1, 2, 3 })); a.AddLast(new LinkedList<int>(new[] { 4, 5, 6 }));
        b.AddLast(new LinkedList<int>(new[] { 1, 2 })); b.AddLast(new LinkedList<int>(new[] { 3, 4 })); b.AddLast(new LinkedList<int>(new[] { 5, 6 }));
        Console.WriteLine("Первая:"); PrintLinked(a); Console.WriteLine("Вторая:"); PrintLinked(b); Console.WriteLine("Результат:"); PrintLinked(MultiplyLinked(a, b));
    }
}
