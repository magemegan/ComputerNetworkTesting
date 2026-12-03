using UnityEngine;
using IndieNet.Core;
using IndieNet.Integration;
using IndieNet.Metrics;
using IndieNet.Diagnostics;

namespace IndieNet
{
    [RequireComponent(typeof(NGOConnectionMonitor))]
    [RequireComponent(typeof(LatencyTracker))]
    public class IndieNetManager : MonoBehaviour
    {
        public static IndieNetManager Instance { get; private set; }

        public NetworkEventRecorder EventRecorder { get; private set; }
        public NetworkMetrics Metrics { get; private set; }
        public DiagnosticEngine Diagnostics { get; private set; }

        private NGOConnectionMonitor connectionMonitor;
        private LatencyTracker latencyTracker;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            EventRecorder = new NetworkEventRecorder();
            Metrics = new NetworkMetrics();
            Diagnostics = new DiagnosticEngine();

            connectionMonitor = GetComponent<NGOConnectionMonitor>();
            latencyTracker = GetComponent<LatencyTracker>();

            connectionMonitor.Initialize(this);
            latencyTracker.Initialize(this);

            Diagnostics.OnDiagnosticDetected += HandleDiagnostic;
        }

        private void HandleDiagnostic(
            DiagnosticRule rule,
            ulong clientId)
        {
            EventRecorder.RecordEvent(
                NetworkEventType.HighLatency,
                clientId,
                rule.RuleName + ": " + rule.Description
            );
        }

        private void OnDestroy()
        {
            if (Diagnostics != null)
                Diagnostics.OnDiagnosticDetected -= HandleDiagnostic;

            if (connectionMonitor != null)
                connectionMonitor.Shutdown();

            if (Instance == this)
                Instance = null;
        }
    }
}
