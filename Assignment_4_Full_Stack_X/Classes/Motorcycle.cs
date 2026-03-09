using Assignment_4_Full_Stack_X.Abstraction;

namespace Assignment_4_Full_Stack_X.Classes
{
    public class Motorcycle : VehicleBase
    {
        public Motorcycle(string brand) : base(brand) { }

        public override void Stop()
        {
            Console.WriteLine($"{Brand} Motorcycle: Stopping with disc brakes.");
        }
    }
}