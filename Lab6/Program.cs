using System.Text;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.WriteLine("Лабораторная 6. Выберите: 1 — упражнение 6.1, 2 — 6.2, 3 — 6.3, 4 — домашнее 6.1, 5 — домашнее 6.2, 6 — домашнее 6.3.");
        Console.WriteLine("Для заданий 6.1 передайте путь к текстовому файлу аргументом программы.");
        string? choice = Console.ReadLine();
        switch (choice)
        {
            case "1": Letters.RunArray(args); break;
            case "2": Matrices.RunArray(); break;
            case "3": Temperatures.RunArray(); break;
            case "4": Letters.RunList(args); break;
            case "5": Matrices.RunLinked(); break;
            case "6": Temperatures.RunDictionary(); break;
            default: Console.WriteLine("Нет такого задания."); break;
        }
    }
}
