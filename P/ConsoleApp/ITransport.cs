namespace ConsoleApp.Models
{
    public interface ITransport
    {
        void Start();
        void Stop();
        double CalculateFuelCost();
        string Name { get; }
        int ID { get; }
    }
}
