namespace Assignment_4_Full_Stack_X.Interfaces
{
    public interface IVehicle
    {
        void Start();
        void Stop();
        double CalculateFuelConsumption(double distance);
    }
}