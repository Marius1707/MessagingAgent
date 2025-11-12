using System.Xml.Serialization;

namespace Common;

public class Payload
{
    public string? Topic { get; set; }
    public string? Message { get; set; }
    
    [XmlIgnore]
    public string? Format { get; set; } 
    
    public string? Sender { get; set; }
    public DateTime Timestamp { get; set; }
}