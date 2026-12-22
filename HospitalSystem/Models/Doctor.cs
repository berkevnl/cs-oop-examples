using System.Runtime.Intrinsics.Arm;

namespace HospitalSystem;

public class Doctor : Person
{
    public string Specialization { get; set; }
    public double Salary { get; set; }

    public Doctor(int id, string name, string surname, string phone, string specialization, double salary) 
    : base(id, name, surname, phone)
    {
        Specialization = specialization;
        Salary = salary;
    }

    public override string ToString()
    {
        return base.ToString() + $"- {Specialization} - {Salary}";
    }
}
