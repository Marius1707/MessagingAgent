using System.Net;
using System.Net.Sockets;
using Common;

namespace Publisher;

public class PublisherSocket
{
    public bool IsConnected { get; private set; }
    private readonly Socket _socket = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

    public async Task TrySend(byte[] data, CancellationToken ct = default)
    {
        try
        {
            if (_socket.Connected)
            {
                await _socket.SendAsync(data, ct);
            }
            else
            {
                ConsoleExtensions.WriteWarning("Socket is not connected");
            }
        }
        catch (Exception e)
        {
            ConsoleExtensions.WriteError("Could not send message:" + e.Message);
        }
    }

    public async Task TryConnectAsync(string ipAddress, int port)
    {
        try
        {
            await _socket.ConnectAsync(new IPEndPoint(IPAddress.Parse(ipAddress), port));
            IsConnected = _socket.Connected;
            
            if (IsConnected)
            {
                ConsoleExtensions.WriteSuccess("Connected to broker successfully");
            }
        }
        catch (Exception ex)
        {
            throw new ConnectionFailedException($"Could not connect to Broker: {ex.Message}");
        }
    }

    public class ConnectionFailedException(string message) : Exception(message);
}