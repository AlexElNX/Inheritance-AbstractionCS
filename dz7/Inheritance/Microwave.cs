namespace dz7.Inheritance
{
    internal class Microwave : Device
    {

        public string Brand { get; set; }
        public int Power { get; set; }
        public string BodyColor { get; set; }
        
        public Microwave(string brand, int power, string bodyColor) 
        {

            Brand = brand;
            Power = power;
            BodyColor = bodyColor;
        }
        public override void Sound()
        {
            Console.WriteLine("Microwave makes sound");
        }
        public override void Show()
        {
            Console.WriteLine("Microwave");
        }
        public override void Desc()
        {
            Console.WriteLine($"Microwave brand: {Brand} \nPower: {Power} \nBody color: {BodyColor}");
            Console.WriteLine();
        }
    }
}
