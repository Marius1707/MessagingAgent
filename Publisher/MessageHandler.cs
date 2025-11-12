using System.Text;
using Common;
using Newtonsoft.Json;

namespace Publisher;

public class MessageHandler
{
    public async Task ProcessAndSendMessageAsync(PublisherSocket publisherSocket)
    {
        var payload = new Payload
        {
            Topic = GetUserInput("Enter Topic: ", "Topic cannot be empty. Try again.")
        };

        if (string.IsNullOrEmpty(payload.Topic)) return;

        payload.Message = GetUserInput("Enter message: ");
        
        string format = GetUserInput("Enter format (json/xml): ")?.ToLower() ?? "json";
        
        payload.Sender = GetUserInput("Enter sender: ") ?? "Unknown";

        payload.Timestamp = DateTime.Now;

        await SendPayloadAsync(publisherSocket, payload, format);
    }

    private string? GetUserInput(string prompt, string? validationMessage = null)
    {
        ConsoleExtensions.WriteInfo(prompt);
        var input = Console.ReadLine();

        if (!string.IsNullOrEmpty(validationMessage) && string.IsNullOrEmpty(input))
        {
            ConsoleExtensions.WriteWarning(validationMessage);
            return null;
        }

        return input;
    }

    private async Task SendPayloadAsync(PublisherSocket publisherSocket, Payload payload, string format)
    {
        try
        {
            string payloadString = SerializePayload(payload, format);
            byte[] data = Encoding.UTF8.GetBytes(payloadString);
            
            await publisherSocket.TrySend(data);

            ConsoleExtensions.WriteInfo($"Message sent to topic '{payload.Topic}': {payload.Message}");
        }
        catch (Exception ex)
        {
            ConsoleExtensions.WriteError($"Error sending message: {ex.Message}");
        }
    }

    private string SerializePayload(Payload payload, string format)
    {
        if (format == "xml")
        {
            return SerializeToXml(payload);
        }
        else
        {
            return SerializeToJson(payload);
        }
    }

    private string SerializeToXml(Payload payload)
    {
        var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(Payload));
        using var stringWriter = new StringWriter();
        xmlSerializer.Serialize(stringWriter, payload);
        payload.Format = "xml";
        
        var xmlString = stringWriter.ToString();
        ConsoleExtensions.WriteXml($"Sending XML: {xmlString}");
        
        return xmlString;
    }

    private string SerializeToJson(Payload payload)
    {
        payload.Format = "json";
        var jsonString = JsonConvert.SerializeObject(payload, Formatting.Indented);
        ConsoleExtensions.WriteJson($"Sending JSON: {jsonString}");
        
        return jsonString;
    }
}