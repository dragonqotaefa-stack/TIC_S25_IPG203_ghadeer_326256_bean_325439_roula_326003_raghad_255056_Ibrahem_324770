using System;

namespace ConsoleApp.Models
{
    public class Car : Transport
    {
        public Car(string name, double fuelConsumption, double distance)
            : base(name, fuelConsumption, distance) { }

        public override double CalculateFuelCost()
        {
            return FuelConsumption * Distance * 0.2;
        }
        public override void Start() { }
        public override void Stop() { }
    }
}
