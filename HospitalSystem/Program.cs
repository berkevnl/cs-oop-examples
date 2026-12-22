namespace HospitalSystem;

    class Program
{
    public static void Main(string[] args)
    {
        PersonController.Add(new Doctor(1, "Mehmet", "Demir", "999 999 99 99", "General", 135000));
        PersonController.Add(new Patient(2, "Ahmet", "Karahan", "444 444 44 44", 18272, DateTime.Now));

        PersonController.GetAll().ForEach(item => System.Console.WriteLine(item));
    }
}