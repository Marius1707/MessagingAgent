using Common;
using Subscriber;

ConsoleExtensions.WriteInfo("Subscriber Starting...");

ConsoleExtensions.WriteInfo("Enter Topic: ");
var topic = Console.ReadLine()?.ToLower() ?? string.Empty;

if (string.IsNullOrEmpty(topic))
{
    ConsoleExtensions.WriteWarning("Topic cannot be empty");
    return;
}

var subscriberSocket = new SubscriberSocket(topic);

try
{
    subscriberSocket.Connect(Settings.BrokerIp, Settings.BrokerPort);
}
catch (Exception ex)
{
    ConsoleExtensions.WriteError($"Error connecting to broker: {ex.Message}");
}

ConsoleExtensions.WriteInfo("Press any key to exit...");
Console.ReadLine();