using System.Net.Sockets;
using Common;

namespace Broker;

internal static class ConnectionStorage
{   
    private static readonly List<ConnectionInfo> Connections;
    private static readonly object Locker;

    public static readonly Dictionary<string, List<Socket>> Subscribers;

    static ConnectionStorage()
    {
        Connections = new List<ConnectionInfo>();
        Locker = new object();
        Subscribers = new Dictionary<string, List<Socket>>();
    }
        
    public static void Add(ConnectionInfo connection)
    {
        lock (Locker)
        {
            var existing = Connections.FirstOrDefault(x => 
                x.Address == connection.Address && x.Topic == connection.Topic);
                
            if (existing == null)
            {
                Connections.Add(connection);
                ConsoleExtensions.WriteInfo($"Added connection: {connection.Address} for topic: {connection.Topic}");
            }
        }
    }

    public static void Remove(string address)
    {
        lock (Locker)
        {
            var toRemove = Connections.Where(x => x.Address == address).ToList();

            foreach (var connection in toRemove)
            {
                Connections.Remove(connection);
                ConsoleExtensions.WriteInfo($"Removed connection from storage: {connection.Address}");

                if (connection.Topic != null && Subscribers.ContainsKey(connection.Topic))
                {
                    if (connection.Socket != null)
                    {
                        Subscribers[connection.Topic].Remove(connection.Socket);
                    }

                    if (Subscribers[connection.Topic].Count == 0)
                    {
                        Subscribers.Remove(connection.Topic);
                        ConsoleExtensions.WriteSuccess($"Removed topic: {connection.Topic}");
                    }
                }
            }
        }
    }

    public static List<ConnectionInfo> GetConnectionsByTopic(string topic)
    {
        lock (Locker)
        {
            return Connections.Where(x => x.Topic == topic).ToList();
        }
    }
}