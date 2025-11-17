namespace dz7.Inheritance
{
    internal class Steamship : Device
    {
        public string EngineType { get; set; }
        public string Purpose { get; set; }

        public Steamship(string engineType, string purpose) 
        {
            EngineType = engineType;
            Purpose = purpose;
        }
        public override void Sound()
        {
            Console.WriteLine("Steamship makes sound");
        }
        public override void Show()
        {
            Console.WriteLine("Steamship");
        }
        public override void Desc()
        {
            Console.WriteLine($"Steamship \nEngine type: {EngineType} \nPurpose: {Purpose}");
            Console.WriteLine();
        }
    }
}
