class Hospital
{
    public string Name { get; }
    public int Capacity { get; }
    public List<string> TreatedDiseases { get; }
    private readonly List<Grandmother> patients = new List<Grandmother>();
    public int Count { get { return patients.Count; } }
    public Hospital(string name, int capacity, params string[] diseases)
    { Name = name; Capacity = capacity; TreatedDiseases = new List<string>(diseases); }
    public bool CanAdmit(Grandmother grandmother)
    {
        if (Count >= Capacity) return false;
        if (grandmother.Diseases.Count == 0) return true;
        int treated = 0;
        foreach (string disease in grandmother.Diseases.Keys)
            if (TreatedDiseases.Contains(disease, StringComparer.OrdinalIgnoreCase)) treated++;
        return treated * 2 > grandmother.Diseases.Count;
    }
    public bool Admit(Grandmother grandmother)
    {
        if (!CanAdmit(grandmother)) return false;
        patients.Add(grandmother); return true;
    }
    public void Print()
    {
        Console.WriteLine($"{Name}: лечат {string.Join(", ", TreatedDiseases)}; занято {Count} из {Capacity}, заполнено {(double)Count / Capacity * 100:F1}%");
        foreach (Grandmother patient in patients) Console.WriteLine("  " + patient.Name);
    }
}
