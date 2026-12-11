class Pictures
{
    public static void Run()
    {
        Console.WriteLine("Задача 1. 32 пары картинок и их перемешивание. Ввод не требуется.");
        List<string> pictures = new List<string>();
        string folder = Path.Combine(AppContext.BaseDirectory, "images");
        for (int i = 1; i <= 32; i++)
        {
            string image = Path.Combine(folder, i.ToString("D2") + ".png");
            if (!File.Exists(image)) { Console.WriteLine("Не найдена картинка: " + image); return; }
            pictures.Add(image); pictures.Add(image);
        }
        Console.WriteLine("Изначальные номера картинок:"); Print(pictures);
        Random random = new Random();
        for (int i = pictures.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1); string temporary = pictures[i]; pictures[i] = pictures[j]; pictures[j] = temporary;
        }
        Console.WriteLine("Перемешанные номера картинок:"); Print(pictures);
        Console.WriteLine("Картинки находятся в папке: " + folder);
    }
    private static void Print(List<string> pictures)
    {
        foreach (string picture in pictures) Console.Write(Path.GetFileNameWithoutExtension(picture) + " ");
        Console.WriteLine();
    }
}
