using System.Text;
using Common;
using Newtonsoft.Json;

namespace Subscriber;

public abstract class PayloadHandler
{
    private static string _topic = "";

    public static void SetTopic(string topic)
    {
        _topic = topic.ToLower();
        ConsoleExtensions.WriteInfo($"Subscriber topic set to: {_topic}");
    }

    public static void Handle(byte[] payloadBytes)
    {
        try
        {
            var payloadString = Encoding.UTF8.GetString(payloadBytes);
            Payload? payload;

            if (payloadString.TrimStart().StartsWith("<?xml") || payloadString.TrimStart().StartsWith("<Payload"))
            {
                // XML
                var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(Payload));
                using var stringReader = new StringReader(payloadString);
                payload = (Payload)xmlSerializer.Deserialize(stringReader)!;
                payload.Format = "xml";
            }
            else
            {
                // JSON
                payload = JsonConvert.DeserializeObject<Payload>(payloadString);
                if (payload != null) payload.Format = "json";
            }

            if(payload != null && payload.Topic?.ToLower() == _topic)
            {
                var timestamp = payload.Timestamp.ToString("HH:mm:ss");
                var sender = payload.Sender ?? "Unknown";
                
                Console.WriteLine($"[{timestamp}] [{payload.Topic}] From {sender}: {payload.Message}");
            }
        }
        catch (Exception ex)
        {
            ConsoleExtensions.WriteError($"Error processing message: {ex.Message}");
        }
    }
}