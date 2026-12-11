class Temperatures
{
    private static readonly string[] Months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
    public static double[] Calculate(int[,] temperature)
    {
        double[] averages = new double[temperature.GetLength(0)];
        for (int month = 0; month < temperature.GetLength(0); month++)
        {
            int sum = 0; for (int day = 0; day < temperature.GetLength(1); day++) sum += temperature[month, day];
            averages[month] = (double)sum / temperature.GetLength(1);
        }
        return averages;
    }
    public static void RunArray()
    {
        Console.WriteLine("Упражнение 6.3. Средняя температура за год, массив [12,30]. Ввод не требуется.");
        int[,] temperature = new int[12, 30]; Random random = new Random();
        for (int month = 0; month < 12; month++) for (int day = 0; day < 30; day++) temperature[month, day] = random.Next(-30, 36);
        double[] averages = Calculate(temperature); double year = 0;
        for (int i = 0; i < 12; i++) { Console.WriteLine($"{Months[i]}: {averages[i]:F1} °C"); year += averages[i]; }
        Console.WriteLine($"Средняя за год: {year / 12:F1} °C");
        Array.Sort(averages); Console.WriteLine("Средние температуры по возрастанию:");
        foreach (double average in averages) Console.Write($"{average:F1}  "); Console.WriteLine();
    }
    public static void RunDictionary()
    {
        Console.WriteLine("Домашнее задание 6.3. Температуры в Dictionary. Ввод не требуется.");
        Dictionary<string, int[]> temperature = new Dictionary<string, int[]>(); Random random = new Random();
        foreach (string month in Months)
        {
            int[] days = new int[30]; for (int day = 0; day < 30; day++) days[day] = random.Next(-30, 36);
            temperature.Add(month, days);
        }
        List<KeyValuePair<string, double>> averages = new List<KeyValuePair<string, double>>(); double year = 0;
        foreach (var month in temperature)
        {
            int sum = 0; foreach (int t in month.Value) sum += t;
            double average = (double)sum / month.Value.Length; averages.Add(new KeyValuePair<string, double>(month.Key, average)); year += average;
            Console.WriteLine($"{month.Key}: {average:F1} °C");
        }
        Console.WriteLine($"Средняя за год: {year / 12:F1} °C");
        averages.Sort((a, b) => a.Value.CompareTo(b.Value)); Console.WriteLine("Средние по возрастанию:");
        foreach (var item in averages) Console.WriteLine($"{item.Key}: {item.Value:F1} °C");
    }
}
