using Common;

namespace Publisher;

internal abstract class Program
{
    private static PublisherSocket? _publisherSocket;
    private static readonly MessageHandler MessageHandler = new();

    public static async Task Main()
    {
        ConsoleExtensions.WriteInfo("Publisher Starting...");

        try
        {
            _publisherSocket = await SocketConnector.ConnectToBrokerAsync();
            
            if (_publisherSocket.IsConnected)
            {
                await RunMessageLoopAsync();
            }
        }
        catch (PublisherSocket.ConnectionFailedException e)
        {
            ConsoleExtensions.WriteWarning("Could not connect to broker");
            ConsoleExtensions.WriteError(e.Message);
        }

        Console.ReadLine();
    }

    private static async Task RunMessageLoopAsync()
    {
        ConsoleExtensions.WriteInfo("Publisher connected to broker. Start typing messages...");

        while (true)
        {
            try
            {
                await MessageHandler.ProcessAndSendMessageAsync(_publisherSocket!);
            }
            catch (Exception ex)
            {
                ConsoleExtensions.WriteError($"Error processing message: {ex.Message}");
            }
        }
    }
}