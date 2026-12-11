class Letters
{
    private const string Vowels = "аеёиоуыэюяaeiouy";
    private const string Consonants = "бвгджзйклмнпрстфхцчшщьъbcdfghjklmnpqrstvwxz";
    // Ь и Ъ — не согласные: пропускаем их отдельно.
    private static bool IsConsonant(char c) { return c != 'ь' && c != 'ъ' && Consonants.Contains(c); }
    public static void Count(char[] letters, out int vowels, out int consonants)
    {
        vowels = 0; consonants = 0;
        foreach (char letter in letters)
        {
            char c = char.ToLowerInvariant(letter);
            if (Vowels.Contains(c)) vowels++;
            else if (IsConsonant(c)) consonants++;
        }
    }
    public static void CountList(List<char> letters, out int vowels, out int consonants)
    {
        vowels = 0; consonants = 0;
        foreach (char letter in letters)
        {
            char c = char.ToLowerInvariant(letter);
            if (Vowels.Contains(c)) vowels++;
            else if (IsConsonant(c)) consonants++;
        }
    }
    private static string? Read(string[] args)
    {
        if (args.Length == 0) { Console.WriteLine("Укажите путь к файлу как аргумент программы."); return null; }
        try { return File.ReadAllText(args[0]); }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException) { Console.WriteLine("Ошибка чтения файла: " + e.Message); return null; }
    }
    public static void RunArray(string[] args)
    {
        Console.WriteLine("Упражнение 6.1. Гласные и согласные в файле: массив символов.");
        string? text = Read(args); if (text == null) return;
        Count(text.ToCharArray(), out int vowels, out int consonants);
        Console.WriteLine($"Гласных: {vowels}; согласных: {consonants}");
    }
    public static void RunList(string[] args)
    {
        Console.WriteLine("Домашнее задание 6.1. Гласные и согласные в файле: List<char>.");
        string? text = Read(args); if (text == null) return;
        List<char> letters = new List<char>(text);
        CountList(letters, out int vowels, out int consonants);
        Console.WriteLine($"Гласных: {vowels}; согласных: {consonants}");
    }
}
