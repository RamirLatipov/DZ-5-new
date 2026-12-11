class Grandmother
{
    public string Name { get; }
    public int Age { get; }
    public Dictionary<string, string> Diseases { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    public Grandmother(string name, int age) { Name = name; Age = age; }
    public void AddDisease(string disease, string medicine) { Diseases.Add(disease, medicine); }
    public override string ToString()
    {
        List<string> details = new List<string>();
        foreach (var pair in Diseases) details.Add(pair.Key + " (" + pair.Value + ")");
        return $"{Name}, {Age} лет; болезни и лекарства: {(details.Count == 0 ? "нет" : string.Join(", ", details))}";
    }
}
