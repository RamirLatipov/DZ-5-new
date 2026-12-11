class Student
{
    public string Surname { get; }
    public string Name { get; }
    public int BirthYear { get; }
    public string Exam { get; }
    public int Score { get; }
    public Student(string surname, string name, int birthYear, string exam, int score)
    { Surname = surname; Name = name; BirthYear = birthYear; Exam = exam; Score = score; }
    public string Key { get { return Surname + " " + Name; } }
    public override string ToString() { return $"{Surname} {Name}, {BirthYear}, {Exam}, {Score} баллов"; }
}
