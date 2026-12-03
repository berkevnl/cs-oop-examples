namespace Vehicles
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Vehicle araba = new Vehicle(0, "Renault", "Kırmızı", 95, "Benzinli", DateOnly.Parse("2026-05-15"));
            araba.ToggleHeadlight();
            araba.ToggleHeadlight();
            araba.Display();

            System.Console.WriteLine();

            Car car1 = new Car(4, 90, 5, 1, "BMW", "Mavi", 500, "Dizel", DateOnly.Parse("2026-03-12"));
            car1.ToggleSunRoof();
            car1.ToggleSunRoof();
            car1.Display();
        }
    }
}