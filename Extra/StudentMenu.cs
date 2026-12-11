class StudentMenu
{
    public static void Run()
    {
        Console.WriteLine("Задача 2. Список студентов из файла. Команды: Новый студент, Удалить, Сортировать, Показать, Выход.");
        string path = Path.Combine(AppContext.BaseDirectory, "students.txt");
        Dictionary<string, Student> dictionary = new Dictionary<string, Student>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(';');
                if (parts.Length != 5 || !int.TryParse(parts[2], out int year) || !int.TryParse(parts[4], out int score)) throw new FormatException("Строка должна иметь вид: фамилия;имя;год;экзамен;баллы.");
                Student student = new Student(parts[0].Trim(), parts[1].Trim(), year, parts[3].Trim(), score);
                if (!dictionary.TryAdd(student.Key, student)) throw new FormatException("Повторный студент: " + student.Key);
            }
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is FormatException)
        { Console.WriteLine("Ошибка файла студентов: " + e.Message); return; }
        List<Student> students = new List<Student>(dictionary.Values);
        Console.WriteLine("Прочитано студентов: " + students.Count); Print(students);
        while (true)
        {
            Console.Write("Команда: "); string? command = Console.ReadLine();
            if (command == null || command.Trim().Equals("Выход", StringComparison.OrdinalIgnoreCase)) return;
            command = command.Trim().ToLowerInvariant();
            if (command == "новый студент")
            {
                Console.Write("Фамилия: "); string surname = (Console.ReadLine() ?? "").Trim();
                Console.Write("Имя: "); string name = (Console.ReadLine() ?? "").Trim();
                Console.Write("Год рождения: "); bool validYear = int.TryParse(Console.ReadLine(), out int year);
                Console.Write("Экзамен: "); string exam = (Console.ReadLine() ?? "").Trim();
                Console.Write("Баллы (0–100): "); bool validScore = int.TryParse(Console.ReadLine(), out int score);
                if (surname == "" || name == "" || exam == "" || !validYear || year < 1900 || year > DateTime.Now.Year || !validScore || score < 0 || score > 100) { Console.WriteLine("Неверные данные."); continue; }
                Student student = new Student(surname, name, year, exam, score);
                if (!dictionary.TryAdd(student.Key, student)) { Console.WriteLine("Такой студент уже есть."); continue; }
                students.Add(student); Console.WriteLine("Студент добавлен.");
            }
            else if (command == "удалить")
            {
                Console.Write("Фамилия и имя: "); string key = (Console.ReadLine() ?? "").Trim();
                if (dictionary.Remove(key, out Student? student)) { students.Remove(student); Console.WriteLine("Студент удалён."); }
                else Console.WriteLine("Студент не найден.");
            }
            else if (command == "сортировать") { students.Sort((a, b) => a.Score.CompareTo(b.Score)); Print(students); }
            else if (command == "показать") Print(students);
            else Console.WriteLine("Неизвестная команда.");
        }
    }
    private static void Print(List<Student> students) { foreach (Student student in students) Console.WriteLine(student); }
}
