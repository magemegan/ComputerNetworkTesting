using System;

namespace IndieNet
{
    public enum NetworkEventType
    {
        ClientConnected,
        ClientDisconnected,
        RpcSent,
        RpcReceived,
        Warning,
        Error
    }

    [Serializable]
    public class NetworkEvent
    {
        public NetworkEventType eventType;
        public ulong clientId;
        public string description;
        public string explanation;
        public string timestamp;

        public NetworkEvent(
            NetworkEventType type,
            ulong client,
            string message,
            string details)
        {
            eventType = type;
            clientId = client;
            description = message;
            explanation = details;
            timestamp = DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
