class HospitalTask
{
    public static void Run()
    {
        Console.WriteLine("Задача 3. Распределение бабуль по больницам.");
        List<Grandmother> people = new List<Grandmother> { new Grandmother("Анна", 75), new Grandmother("Мария", 82), new Grandmother("Ольга", 71), new Grandmother("Вера", 78) };
        people[0].AddDisease("простуда", "лекарство от простуды");
        people[1].AddDisease("простуда", "лекарство от простуды"); people[1].AddDisease("суставы", "лекарство для суставов");
        people[3].AddDisease("редкая болезнь", "назначенное лекарство");
        Stack<Hospital> hospitals = new Stack<Hospital>();
        hospitals.Push(new Hospital("Городская больница", 2, "простуда", "суставы"));
        hospitals.Push(new Hospital("Районная больница", 1, "простуда"));
        Queue<Grandmother> queue = new Queue<Grandmother>();
        HashSet<int> entered = new HashSet<int>();
        Console.WriteLine("Список бабуль:");
        for (int i = 0; i < people.Count; i++) Console.WriteLine($"{i + 1}. {people[i]}");
        Console.WriteLine("Список больниц: в стеке первой рассматривается районная.");
        foreach (Hospital hospital in hospitals) hospital.Print();
        Console.WriteLine("Введите номера бабуль по одному в порядке поступления; 0 — закончить ввод и распределить.");
        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null || input.Trim() == "0") break;
            if (!int.TryParse(input, out int number) || number < 1 || number > people.Count) { Console.WriteLine("Введите номер из списка или 0."); continue; }
            if (!entered.Add(number)) { Console.WriteLine("Эта бабуля уже в очереди."); continue; }
            queue.Enqueue(people[number - 1]); Console.WriteLine(people[number - 1].Name + " добавлена в очередь.");
        }
        while (queue.Count > 0)
        {
            Grandmother grandmother = queue.Dequeue(); bool admitted = false;
            foreach (Hospital hospital in hospitals)
            {
                if (hospital.Admit(grandmother)) { Console.WriteLine($"{grandmother.Name}: {hospital.Name}"); admitted = true; break; }
            }
            if (!admitted) Console.WriteLine(grandmother.Name + ": нет подходящей свободной больницы.");
        }
        Console.WriteLine("Итог по больницам:"); foreach (Hospital hospital in hospitals) hospital.Print();
    }
}
