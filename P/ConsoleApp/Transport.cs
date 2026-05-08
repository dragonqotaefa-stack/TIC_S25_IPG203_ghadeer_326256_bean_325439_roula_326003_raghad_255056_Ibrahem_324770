using System;

namespace ConsoleApp.Models
{
    public abstract class Transport : ITransport
    {
        private static int _counter = 1;
        private readonly int _id;
        private string _name;
        private double _fuelConsumption;
        private double _distance;

        public int ID => _id;
        public string Name { get => _name; protected set => _name = value; }
        public double FuelConsumption { get => _fuelConsumption; protected set => _fuelConsumption = value; }
        public double Distance { get => _distance; protected set => _distance = value; }

        protected Transport(string name, double fuelConsumption, double distance)
        {
            _id = _counter++;
            _name = name;
            _fuelConsumption = fuelConsumption;
            _distance = distance;
        }

        public abstract double CalculateFuelCost();
        public virtual void Start() { }
        public virtual void Stop() { }
    }
}
