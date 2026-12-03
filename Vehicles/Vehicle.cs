namespace Vehicles
{
    public class Vehicle
    {
        // Özellikler
        public int Id { get; set; }
        public string Model { get; set; }
        public DateOnly ManufacturDate { get; set; }
        public bool Headlight { get; set; } = false;
        public string Color { get; set; }
        public int EngineVolume { get; set; }
        public string FuelType { get; set; }

        // Yapıcı - Constructor
        public Vehicle(int id, string model, DateOnly manufacturDate)
        {
            Id = id;
            Model = model;
            ManufacturDate = manufacturDate;
        }

        public Vehicle(int id, string model, string color, int engineVolume, string fuelType, DateOnly manufacturDate) : this(id, model, manufacturDate)
        {
            Color = color;
            EngineVolume = engineVolume;
            FuelType = fuelType;
        }

        // Metotlar - İşlemler
        public void ToggleHeadlight()
        {
            Headlight = Headlight != true ? true : false;
            System.Console.WriteLine($"Far: {Headlight}");
        }

        public void StartEngine()
        {
            System.Console.WriteLine("Motor çalıştı!");
        }

        public void StopEngine()
        {
            System.Console.WriteLine("Motor durdu!");
        }

        public void Display()
        {
            System.Console.WriteLine($"ID: {Id}\nModel: {Model}\nRenk: {Color}\nÜretim Yılı: {ManufacturDate}\n" +
            $"Motor Hacmi: {EngineVolume}\nYakıt Türü: {FuelType}");
        }
    }
}