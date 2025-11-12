using System.Net.Sockets;
using System.Text;
using Common;
using Newtonsoft.Json;

namespace Broker;

public abstract class PayloadHandler
{
    public static void Handle(ConnectionInfo connectionInfo, int bytesRead)
    {
        var payloadString = Encoding.UTF8.GetString(connectionInfo.Data, 0, bytesRead).Trim();

        if (payloadString.StartsWith("subscribe#"))
        {
            var topic = payloadString.Split("subscribe#").LastOrDefault();
            if (!string.IsNullOrEmpty(topic))
            {
                connectionInfo.Topic = topic;
                
                ConnectionStorage.Add(connectionInfo);
                
                lock (ConnectionStorage.Subscribers)
                {
                    if (!ConnectionStorage.Subscribers.ContainsKey(topic))
                        ConnectionStorage.Subscribers[topic] = new List<Socket>();

                    if (connectionInfo.Socket != null && 
                        !ConnectionStorage.Subscribers[topic].Contains(connectionInfo.Socket))
                    {
                        ConnectionStorage.Subscribers[topic].Add(connectionInfo.Socket);
                    }
                }
                
                ConsoleExtensions.WriteSuccess($"Client {connectionInfo.Address} subscribed to topic '{topic}'");
            }
        }
        else
        {
            try
            {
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
                
                if (payload != null && !string.IsNullOrEmpty(payload.Topic))
                {
                    PayloadStorage.Add(payload);
                    ConsoleExtensions.WriteSuccess($"Received {payload.Format?.ToUpper()} message for topic '{payload.Topic}': {payload.Message}");
                }
            }
            catch (Exception ex)
            {
                ConsoleExtensions.WriteError($"Error deserializing payload: {ex.Message}");
            }
        }
    }
}