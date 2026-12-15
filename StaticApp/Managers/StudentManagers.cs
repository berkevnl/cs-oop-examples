using Microsoft.VisualBasic;

namespace StaticApp;

public static class StudentManagers
{
    private static List<Student> _students;

    static StudentManagers()
    {
        _students = new List<Student>();
    }

    public static void Add(Student item)
    {
        _students.Add(item);
    }

    public static Student GetById(int id)
    {
        foreach (var student in _students)
        {
            if (student.Id == id) return student;
        }
        throw new ArgumentOutOfRangeException($"Given ID {id} not found!");
    }

    
}
