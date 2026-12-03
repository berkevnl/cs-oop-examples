using EmployeeExample;

Employee emp1 = new Employee(); // constructor olmasa da varmış gibi çalışır
emp1.FirstName = "Murat";
emp1.LastName = "Yuce";
emp1.Salary = 20_000;
System.Console.WriteLine($"{emp1.FirstName} {emp1.LastName} {emp1.Salary}");

Employee emp2 = new Employee()
{
    FirstName = "Eren",
    LastName = "Yilmaz",
    Salary = 125_000
};

System.Console.WriteLine($"{emp2.FirstName} {emp2.LastName} {emp2.Salary}");

