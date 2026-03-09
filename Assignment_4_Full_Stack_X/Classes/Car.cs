using Assignment_4_Full_Stack_X.Abstraction;

namespace Assignment_4_Full_Stack_X.Classes
{
    public class Car : VehicleBase
    {
        public Car(string brand) : base(brand) { }

        public override void Stop()
        {
            Console.WriteLine($"{Brand} Car: Stopping with hydraulic brakes.");
        }

        public override double CalculateFuelConsumption(double distance)
        {
            // Base logic + 10% extra
            return base.CalculateFuelConsumption(distance) * 1.10;
        }
    }
}