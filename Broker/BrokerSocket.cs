using System.Net;
using System.Net.Sockets;
using Common;

namespace Broker;

public class BrokerSocket
{
    private readonly Socket _socket = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    private const int ConnectionLimit = 8;

    public void Start(string ip, int port)
    {
        _socket.Bind(new IPEndPoint(IPAddress.Parse(ip), port));
        _socket.Listen(ConnectionLimit);
        ConsoleExtensions.WriteInfo($"Broker started on {ip}:{port}");
        Accept();
    }

    private void Accept()
    {
        try
        {
            _socket.BeginAccept(AcceptedCallback, null);
        }
        catch (Exception ex)
        {
            ConsoleExtensions.WriteError($"Error in Accept: {ex.Message}");
        }
    }

    private void AcceptedCallback(IAsyncResult asyncResult)
    {
        ConnectionInfo connection = new ConnectionInfo();

        try
        {
            connection.Socket = _socket.EndAccept(asyncResult);
            connection.Address = connection.Socket.RemoteEndPoint?.ToString() ?? string.Empty;
            ConsoleExtensions.WriteSuccess($"Client connected: {connection.Address}");
            
            if (connection.Socket.Connected)
            {
                connection.Socket.BeginReceive(connection.Data, 0,
                    connection.Data.Length, SocketFlags.None,
                    ReceiveCallback, connection);
            }
        }
        catch (ObjectDisposedException)
        {
            ConsoleExtensions.WriteInfo("Socket was disposed");
        }
        catch (Exception e)
        {
            ConsoleExtensions.WriteWarning("Could not accept connection: " + e.Message);
        }
        finally
        {
            Accept();
        }
    }

    private void ReceiveCallback(IAsyncResult asyncResult)
    {
        ConnectionInfo connection = (asyncResult.AsyncState as ConnectionInfo)!;

        try
        {
            if (connection.Socket == null || !connection.Socket.Connected)
            {
                ConsoleExtensions.WriteWarning($"Socket not connected for {connection.Address}");
                RemoveConnection(connection);
                return;
            }

            int buffSize = connection.Socket.EndReceive(asyncResult, out var response);

            if (response == SocketError.Success && buffSize > 0)
            {
                PayloadHandler.Handle(connection, buffSize);
                
                if (connection.Socket.Connected)
                {
                    connection.Socket.BeginReceive(connection.Data, 0,
                        connection.Data.Length, SocketFlags.None,
                        ReceiveCallback, connection);
                }
                else
                {
                    RemoveConnection(connection);
                }
            }
            else if (buffSize == 0) 
            {
                ConsoleExtensions.WriteInfo($"Client disconnected: {connection.Address}");
                RemoveConnection(connection);
            }
        }
        catch (ObjectDisposedException)
        {
            ConsoleExtensions.WriteInfo($"Socket disposed for {connection.Address}");
            RemoveConnection(connection);
        }
        catch (SocketException se) when (se.SocketErrorCode == SocketError.ConnectionReset)
        {
            ConsoleExtensions.WriteInfo($"Connection reset by client: {connection.Address}");
            RemoveConnection(connection);
        }
        catch (Exception e)
        {
            ConsoleExtensions.WriteWarning($"Cannot receive data from client {connection.Address}: {e.Message}");
            RemoveConnection(connection);
        }
    }

    private void RemoveConnection(ConnectionInfo connection)
    {
        try
        {
            if (connection.Address != null)
            {
                ConnectionStorage.Remove(connection.Address);
                ConsoleExtensions.WriteInfo($"Removed connection: {connection.Address}");
            }
            connection.Socket?.Close();
        }
        catch (Exception ex)
        {
            ConsoleExtensions.WriteError($"Error removing connection: {ex.Message}");
        }
    }
}