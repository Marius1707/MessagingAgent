using System.Net.Sockets;
using System.Text;
using Common;
using Newtonsoft.Json;

namespace Broker;

public class Worker
{
    public void DoMessageWork()
    {
        ConsoleExtensions.WriteInfo("Worker started...");
        
        while (true)
        {
            try
            {
                if (!PayloadStorage.IsEmpty())
                {
                    var payload = PayloadStorage.GetNext();

                    if (payload != null && !string.IsNullOrEmpty(payload.Topic))
                    {
                        ConsoleExtensions.WriteInfo($"Processing {payload.Format?.ToUpper()} message for topic: {payload.Topic}");
                        
                        if (ConnectionStorage.Subscribers.ContainsKey(payload.Topic))
                        {
                            var subscribers = ConnectionStorage.Subscribers[payload.Topic].ToList();
                            
                            string payloadString;
                            if (payload.Format == "xml")
                            {
                                var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(Payload));
                                using var stringWriter = new StringWriter();
                                xmlSerializer.Serialize(stringWriter, payload);
                                payloadString = stringWriter.ToString();
                            }
                            else
                            {
                                payloadString = JsonConvert.SerializeObject(payload);
                            }
                            
                            byte[] data = Encoding.UTF8.GetBytes(payloadString);

                            var disconnectedSubscribers = new List<Socket>();

                            foreach (var subscriber in subscribers)
                            {
                                try
                                {
                                    if (subscriber.Connected)
                                    {
                                        subscriber.Send(data);
                                        ConsoleExtensions.WriteSuccess($"Message sent to subscriber on topic '{payload.Topic}'");
                                    }
                                    else
                                    {
                                        disconnectedSubscribers.Add(subscriber);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    ConsoleExtensions.WriteError($"Error sending to subscriber: {ex.Message}");
                                    disconnectedSubscribers.Add(subscriber);
                                }
                            }

                            if (disconnectedSubscribers.Any())
                            {
                                lock (ConnectionStorage.Subscribers)
                                {
                                    foreach (var disconnected in disconnectedSubscribers)
                                    {
                                        ConnectionStorage.Subscribers[payload.Topic].Remove(disconnected);
                                    }
                                    
                                    if (ConnectionStorage.Subscribers[payload.Topic].Count == 0)
                                    {
                                        ConnectionStorage.Subscribers.Remove(payload.Topic);
                                    }
                                }
                            }
                        }
                        else
                        {
                            ConsoleExtensions.WriteWarning($"No subscribers for topic: {payload.Topic}");
                        }
                    }
                }
                
                Thread.Sleep(100);
            }
            catch (Exception ex)
            {
                ConsoleExtensions.WriteError($"Error in worker: {ex.Message}");
                Thread.Sleep(1000);
            }
        }
    }
}