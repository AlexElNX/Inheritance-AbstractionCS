namespace dz7.Inheritance
{
    internal class Device
    {
        public Device() { }

        virtual public void Sound()
        {
            Console.WriteLine("Device makes sound");
        }
        virtual public void Show()
        {
            Console.WriteLine("Device");
        }
        virtual public void Desc()
        {
            Console.WriteLine("It is device");
            Console.WriteLine();
        }

    }
}
