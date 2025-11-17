namespace dz7.Inheritance
{
    internal class Car : Device
    {
        public string Brand { get; set; }
        public int HorsePower { get; set; }
        public string BodyType {  get; set; }
        public int Mileage { get; set; }
        public Car(string brand, int hp, string bodyType, int mileage) 
        {
            Brand = brand;
            HorsePower = hp;
            BodyType = bodyType;
            Mileage = mileage;
        }
        public override void Sound()
        {
            Console.WriteLine("Car makes sound");
        }
        public override void Show()
        {
            Console.WriteLine($"Car brand: {Brand}");
        }
        public override void Desc()
        {
            Console.WriteLine($"Car brand: {Brand} \nHorse power: {HorsePower} \nBody type: {BodyType} " +
                $"\nMileage: {Mileage}");
            Console.WriteLine();
        }
    }
}
