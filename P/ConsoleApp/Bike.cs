using System;

namespace ConsoleApp.Models
{
    public class Bike : Transport
    {
        public Bike(string name, double fuelConsumption, double distance)
            : base(name, fuelConsumption, distance) { }

        public override double CalculateFuelCost()
        {
            return FuelConsumption * Distance * 0.05;
        }
        public override void Start() { }
        public override void Stop() { }
    }
}
