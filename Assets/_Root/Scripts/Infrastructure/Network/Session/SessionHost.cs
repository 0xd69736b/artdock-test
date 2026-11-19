using Core.Network.Config;
using System;
using Unity.Netcode;
using Zenject;

namespace Core.Network.Session
{
    public class SessionHost : IInitializable, IDisposable
    {
        private readonly NetworkManager networkManager;
        private readonly SessionConfig sessionConfig;
        private readonly SessionStateProvider sessionStateProvider;
        private readonly PlayerRegistry registry;

        public SessionHost(NetworkManager networkManager, SessionConfig sessionConfig, 
                           SessionStateProvider sessionStateProvider, PlayerRegistry registry) 
        {
            this.networkManager = networkManager;
            this.sessionConfig = sessionConfig;
            this.sessionStateProvider = sessionStateProvider;
            this.registry = registry;
        }

        public void Dispose()
        {
            if (networkManager == null)
                return;

            networkManager.OnClientConnectedCallback -= OnClientConnected;
            networkManager.OnClientDisconnectCallback -= OnClientDisconnected;
            networkManager.OnServerStarted -= OnServerStarted;
        }

        public void Initialize()
        {
            networkManager.OnClientConnectedCallback += OnClientConnected;
            networkManager.OnClientDisconnectCallback += OnClientDisconnected;
            networkManager.OnServerStarted += OnServerStarted;
        }

        private void OnServerStarted()
        {
            networkManager.SpawnManager.InstantiateAndSpawn(sessionConfig.SessionStatePrefab, destroyWithScene: false);

            foreach (ulong clientId in networkManager.ConnectedClientsIds)
                AddPlayer(clientId);
        }

        private void OnClientConnected(ulong clientId)
        {
            if (networkManager.IsServer && sessionStateProvider.IsActive) 
                AddPlayer(clientId);
        }

        private void OnClientDisconnected(ulong clientId)
        {
            if (networkManager.IsServer && sessionStateProvider.IsActive) 
                sessionStateProvider.State.RemovePlayer(clientId);
        }

        private void AddPlayer(ulong clientId)
        {
            string name = registry.TryGet(clientId, out ConnectedPlayer p) ? p.PlayerName : $"Player {clientId}";
            sessionStateProvider.State.AddOrUpdatePlayer(clientId, name);
        }
    }
}
