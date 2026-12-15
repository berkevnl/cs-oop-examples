namespace StaticApp;

public class Student
{
    public Student(int id, string fullName, int grade)
    {
        Id = id;
        FullName = fullName;
        Grade = grade;
    }

    public int Id { get; set; }
    public string FullName { get; set; }
    public int Grade { get; set; }

    public override string ToString()
    {
        return $"{Id} - {FullName} - {Grade}";
    }
}
