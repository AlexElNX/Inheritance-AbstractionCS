using dz7.Abstraction;
using dz7.Inheritance;

namespace dz7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Porsche", 701, "Coupe", 100);
            car.Desc();

            Kettle kettle = new Kettle("Phillips", "Plastic", 2);
            kettle.Desc();

            Microwave microwave = new Microwave("Phillips", 1000, "Black");
            microwave.Desc();

            Steamship steamship = new Steamship("Turbine", "Passenger");
            steamship.Desc();


            President president = new President();
            president.Print();
        }
    }
}
