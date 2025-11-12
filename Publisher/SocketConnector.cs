using Common;

namespace Publisher;

public static class SocketConnector
{
    public static async Task<PublisherSocket> ConnectToBrokerAsync()
    {
        var publisherSocket = new PublisherSocket();

        await publisherSocket.TryConnectAsync(Settings.BrokerIp, Settings.BrokerPort);

        return publisherSocket;
    }
}