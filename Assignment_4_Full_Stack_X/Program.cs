using Assignment_4_Full_Stack_X.Classes;
using Assignment_4_Full_Stack_X.Interfaces;

IVehicle myCar = new Car("Toyota");
IVehicle myBike = new Motorcycle("Yamaha");

myCar.Start();
myCar.Stop();
Console.WriteLine($"Car Fuel Used: {myCar.CalculateFuelConsumption(100)}L");

Console.WriteLine("---");

myBike.Start();
myBike.Stop();
Console.WriteLine($"Bike Fuel Used: {myBike.CalculateFuelConsumption(100)}L");