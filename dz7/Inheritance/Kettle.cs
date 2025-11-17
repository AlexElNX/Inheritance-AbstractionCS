namespace dz7.Inheritance
{
    internal class Kettle : Device
    {
        public string Brand { get; set; }
        public string BodyMaterial { get; set; }
        public int Volume { get; set; }
        public Kettle(string brand, string bodyMaterial, int volume)
        {
            Brand = brand;
            BodyMaterial = bodyMaterial;
            Volume = volume;
        }
        public override void Sound()
        {
            Console.WriteLine("Kettle makes sound");
        }
        public override void Show()
        {
            Console.WriteLine("Kettle");
        }
        public override void Desc()
        {
            Console.WriteLine($"Kettle brand: {Brand} \nBody material: {BodyMaterial} \nVolume: {Volume}");
            Console.WriteLine();
        }

    }
}
