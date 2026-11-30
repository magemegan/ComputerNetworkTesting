using System;
using System.Collections.Generic;

namespace IndieNet
{
    public static class NetworkEventRecorder
    {
        private static List<NetworkEvent> events =
            new List<NetworkEvent>();

        public static event Action<NetworkEvent> OnEventRecorded;

        public static IReadOnlyList<NetworkEvent> Events => events;

        public static void RecordEvent(NetworkEvent networkEvent)
        {
            events.Add(networkEvent);

            OnEventRecorded?.Invoke(networkEvent);
        }

        public static void ClearEvents()
        {
            events.Clear();
        }
    }
}
