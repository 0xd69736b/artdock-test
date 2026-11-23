using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Network.Session
{
    /// <summary>
    /// Host-side: once per second writes each client's RTT into the replicated player list.
    /// Asks the active NetworkTransport, so it works for any transport that reports RTT.
    /// </summary>
    public class PingReporter : ITickable
    {
        private const float INTERVAL_SECONDS = 1f;

        private readonly NetworkManager networkManager;
        private readonly SessionStateProvider sessionStateProvider;
        private float nextReportTime;

        public PingReporter(NetworkManager networkManager, SessionStateProvider sessionStateProvider)
        {
            this.networkManager = networkManager;
            this.sessionStateProvider = sessionStateProvider;
        }

        public void Tick()
        {
            if (!networkManager.IsServer || !sessionStateProvider.IsActive || Time.unscaledTime < nextReportTime)
                return;

            nextReportTime = Time.unscaledTime + INTERVAL_SECONDS;
            NetworkTransport transport = networkManager.NetworkConfig.NetworkTransport;
            foreach (ulong clientId in networkManager.ConnectedClientsIds)
            {
                if (clientId != NetworkManager.ServerClientId)
                    sessionStateProvider.State.SetPing(clientId, (int)transport.GetCurrentRtt(clientId));
            }
        }
    }
}