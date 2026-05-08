using System;
using System.Collections.Generic;
using ConsoleApp.Models;

namespace ConsoleApp.Services
{
    public delegate void TransportEventHandler(object sender, TransportEventArgs e);
    public class TransportEventArgs : EventArgs
    {
        public ITransport Transport { get; }
        public TransportEventArgs(ITransport transport) { Transport = transport; }
    }

    public class TransportManager
    {
        private List<ITransport> _transports = new List<ITransport>();
        public static int TotalTransports { get; private set; }
        public event TransportEventHandler TransportAdded;

        public void AddTransport(ITransport transport)
        {
            _transports.Add(transport);
            TotalTransports++;
            TransportAdded?.Invoke(this, new TransportEventArgs(transport));
        }
        public void RemoveTransport(int id)
        {
            _transports.RemoveAll(t => t.ID == id);
        }
        public IEnumerable<ITransport> GetAll() => _transports;
    }
}
