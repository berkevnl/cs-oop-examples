namespace DDD.Models;

public class Student
{
    public Student(int studentId, string name, double gPA)
    {
        StudentId = studentId;
        Name = name;
        GPA = gPA;
    }

    public int StudentId { get; set; } // primary key
    public string Name { get; set; }
    public double GPA { get; set; }

    public override string ToString()
    {
        return $"------\nID: {StudentId}\nName: {Name}\nGPA: {GPA:F2}\n------\n";
    }
}