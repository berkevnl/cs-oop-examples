namespace Vehicles
{
    public class Car : Vehicle
    {   
        // Property
        public int NumberOfWheels { get; set; }
        public float Size { get; set; }
        public int NumberOfPeople { get; set; }
        public bool SunRoof { get; set; } = false;

        // Constructor
        public Car(int numberOfWheels, float size, int numberOfPeople, int id, string model, string color, int engineVolume, string fuelType, DateOnly manufacturDate)
        : base(id, model, color, engineVolume, fuelType, manufacturDate)
        {
            NumberOfWheels = numberOfWheels;
            Size = size;
            NumberOfPeople = numberOfPeople;
        }

        // Methods
        public void ToggleSunRoof()
        {
            SunRoof = SunRoof != true ? true : false;
            System.Console.WriteLine($"Güneşlik: {SunRoof}");
        }

        public void Display()
        {
            base.Display();
            System.Console.WriteLine($"Lastik Sayısı: {NumberOfWheels}\nBagaj Hacmi: {Size}\nİnsan Kapasitesi: {NumberOfPeople}");
        }
    }
}