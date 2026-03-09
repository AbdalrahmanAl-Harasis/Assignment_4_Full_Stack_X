using Assignment_4_Full_Stack_X.Interfaces;

namespace Assignment_4_Full_Stack_X.Abstraction
{
    public abstract class VehicleBase : IVehicle
    {
        public string Brand { get; set; }

        public VehicleBase(string brand)
        {
            Brand = brand;
        }

        public void Log(string message)
        {
            Console.WriteLine($"[Vehicle Log]: {message}");
        }

        public virtual void Start()
        {
            Log($"{Brand} is starting its engine.");
        }

        public abstract void Stop();

        public virtual double CalculateFuelConsumption(double distance)
        {
            return distance * 0.05;
        }
    }
}