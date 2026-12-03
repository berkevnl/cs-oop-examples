namespace EmployeeExample;

public class Employee
{
    // Fields
    private string _firstName;
    private string _lastName;
    private decimal _salary;
    private decimal _minSalary;

    // Constructor
    public Employee()
    {
        Console.WriteLine("Yapıcı metot çalıştı.");
        _firstName = "Belirtilmedi";
        _lastName = "Belirtilmedi";
        _minSalary = 28_000m;
        _salary = _minSalary;
    }

    // Properties
    public string FirstName
    {
        get { return _firstName; }
        set { _firstName = value; }
    }

    public string LastName
    {
        get { return _lastName; }
        set { _lastName = value; }
    }

    public decimal Salary
    {
        get { return _salary; }
        set
        {
            if (value < _minSalary)
            {
                Console.WriteLine("Asgari ücret altında maaş ataması gerçekleştirilemez.");
                _salary = _minSalary;
                return;
            }
            _salary = value;
        }
    }
}
