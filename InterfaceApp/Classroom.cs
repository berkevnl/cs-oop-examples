namespace InterfaceApp;

public class Classroom : IMyEnumerable<Student>
{
    private List<Student> _students;

    public Classroom()
    {
        _students = new List<Student>();
    }

    public void Add(Student student)
    {
        _students.Add(student);
    }

    public void GetAll()
    {
        foreach (var student in _students)
        {
            System.Console.WriteLine($"{student}\n");
        }
    }

    public void Sort()
    {
        _students.Sort();
    }

    public IMyEnumerator<Student> GetEnumerator()
    {
        return new StudentEnumerator(_students);
    }
}

public class StudentEnumerator : IMyEnumerator<Student>
{
    private List<Student> _students;
    private int _position = -1;

    public StudentEnumerator(List<Student> students)
    {
        _students = students;
    }

    public Student Current => _students[_position];

    public bool MoveNext()
    {
        _position++;
        return _position >= 0 && _position < _students.Count;
    }

    public void Reset()
    {
        _position = -1;
    }
}
