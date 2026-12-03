namespace InterfaceApp;

public class Student : IComparable<Student>
{
    public string FullName { get; set; }
    public double GPA { get; set; }

    public Student(string fullName, double gpa)
    {
        FullName = fullName;
        GPA = gpa;
    }

    public int CompareTo(Student other)
    {
        return GPA.CompareTo(other.GPA);
    }

    public override string ToString() => $"{FullName} - GPA: {GPA:F2}";
}
