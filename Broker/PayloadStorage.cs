using System.Collections.Concurrent;
using Common;

namespace Broker;

static class PayloadStorage
{
    private static readonly ConcurrentQueue<Payload> PayloadsQueue;

    static PayloadStorage()
    {
        PayloadsQueue = new ConcurrentQueue<Payload>();
    }
    
    public static void Add(Payload? payload)
    {
        if (payload != null)
        {
            PayloadsQueue.Enqueue(payload);
        }
    }
    
    public static Payload? GetNext()
    {
        PayloadsQueue.TryDequeue(out var payload);
        return payload;
    }
    
    public static bool IsEmpty()
    {
        return PayloadsQueue.IsEmpty;
    }
}