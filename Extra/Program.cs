using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.WriteLine("Дополнительные задачи: 1 — пары картинок, 2 — студенты, 3 — больницы, 4 — кратчайший путь.");
        switch (Console.ReadLine())
        {
            case "1": Pictures.Run(); break;
            case "2": StudentMenu.Run(); break;
            case "3": HospitalTask.Run(); break;
            case "4": GraphTask.Run(); break;
            default: Console.WriteLine("Нет такой задачи."); break;
        }
    }
}
