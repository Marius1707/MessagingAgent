using System.Net.Sockets;

namespace Common;

public class ConnectionInfo
{
    private const int BufferSize = 1024;

    public byte[] Data { get; set; } = new byte[BufferSize];
    
    public Socket? Socket { get; set; }
    
    public string? Address { get; set; }
    
    public string? Topic { get; set; }
}