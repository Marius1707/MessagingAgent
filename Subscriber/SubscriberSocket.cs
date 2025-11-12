using System.Net;
using System.Net.Sockets;
using System.Text;
using Common;

namespace Subscriber;

public class SubscriberSocket(string topic)
{
    private readonly Socket _socket = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    private readonly string _topic = topic.ToLower();

    public void Connect(string ipAddress, int port)
    {
        try
        {
            _socket.BeginConnect(new IPEndPoint(IPAddress.Parse(ipAddress), port), ConnectedCallBack, null);
        }
        catch (Exception ex)
        {
            ConsoleExtensions.WriteError($"Error connecting: {ex.Message}");
        }
    } 

    private void ConnectedCallBack(IAsyncResult asyncResult)
    {
        try
        {
            _socket.EndConnect(asyncResult);
            
            if (_socket.Connected)
            {
                ConsoleExtensions.WriteSuccess("Connected to Broker successfully");

                PayloadHandler.SetTopic(_topic);

                Subscribe();
                StartReceive();
            }
            else
            {
                ConsoleExtensions.WriteWarning("Could not connect to Broker");
            }
        }
        catch (Exception ex)
        {
            ConsoleExtensions.WriteError($"Connection error: {ex.Message}");
        }
    }

    private void Subscribe()
    {
        try
        {
            var data = Encoding.UTF8.GetBytes($"subscribe#" + _topic);
            Send(data);
            ConsoleExtensions.WriteSuccess($"Subscribed to topic: {_topic}");
        }
        catch (Exception ex)
        {
            ConsoleExtensions.WriteError($"Error subscribing: {ex.Message}");
        }
    }

    private void Send(byte[] data)
    {
        try
        {
            if (_socket.Connected)
            {
                _socket.Send(data);
            }
            else
            {
                ConsoleExtensions.WriteError("Cannot send - socket not connected");
            }
        }
        catch (Exception e)
        {
            ConsoleExtensions.WriteError("Could not send data: " + e.Message);
        }
    }

    private void StartReceive()
    {
        try
        {
            if (_socket.Connected)
            {
                ConnectionInfo connection = new ConnectionInfo
                {
                    Socket = _socket
                };

                _socket.BeginReceive(connection.Data, 0,
                    connection.Data.Length, SocketFlags.None,
                    ReceiveCallback, connection);
            }
        }
        catch (Exception ex)
        {
            ConsoleExtensions.WriteError($"Error starting receive: {ex.Message}");
        }
    }
    
    private void ReceiveCallback(IAsyncResult asyncResult)
    {
        ConnectionInfo connectionInfo = (asyncResult.AsyncState as ConnectionInfo)!;

        try
        {
            if (!_socket.Connected)
            {
                ConsoleExtensions.WriteError("Socket not connected, stopping receive");
                return;
            }

            int buffSize = _socket.EndReceive(asyncResult, out var response);

            if (response == SocketError.Success && buffSize > 0)
            {
                byte[] payloadBytes = new byte[buffSize];
                Array.Copy(connectionInfo.Data, payloadBytes, payloadBytes.Length);

                PayloadHandler.Handle(payloadBytes);

                if (_socket.Connected)
                {
                    _socket.BeginReceive(connectionInfo.Data, 0,
                        connectionInfo.Data.Length, SocketFlags.None,
                        ReceiveCallback, connectionInfo);
                }
            }
            else if (buffSize == 0) 
            {
                ConsoleExtensions.WriteInfo("Disconnected from broker");
                _socket.Close();
            }
        }
        catch (ObjectDisposedException)
        {
            ConsoleExtensions.WriteInfo("Socket was disposed");
        }
        catch (SocketException se) when (se.SocketErrorCode == SocketError.ConnectionReset)
        {
            ConsoleExtensions.WriteInfo("Connection reset by broker");
            _socket.Close();
        }
        catch (Exception e)
        {
            ConsoleExtensions.WriteError("Cannot receive data from broker: " + e.Message);
            
            _socket.Close();
        }
    }
}