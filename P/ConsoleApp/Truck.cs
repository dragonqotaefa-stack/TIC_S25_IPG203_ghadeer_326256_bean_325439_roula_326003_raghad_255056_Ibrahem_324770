using System;

namespace ConsoleApp.Models
{
    public class Truck : Transport
    {
        public Truck(
              string name, 
              double fuelConsumption, 
              double distance)
            : base(name, fuelConsumption, distance) { }

        public override double CalculateFuelCost()
        {
            return FuelConsumption * Distance * 0.4;
        }
        public override void Start() { }
        public override void Stop() { }
    }
}
