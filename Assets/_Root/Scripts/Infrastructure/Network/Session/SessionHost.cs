using Core.Network.Config;
using Core.Network.Levels;
using Core.Network.Lobby;
using System;
using Unity.Netcode;
using Zenject;

namespace Core.Network.Session
{
    public class SessionHost : IInitializable, IDisposable, ILobbyController
    {
        private readonly NetworkManager networkManager;
        private readonly SessionConfig sessionConfig;
        private readonly SessionStateProvider sessionStateProvider;
        private readonly PlayerRegistry registry;
        private readonly LevelLoadCoordinator loadCoordinator;

        public bool CanStartGame => networkManager.IsHost && sessionStateProvider.IsActive && sessionStateProvider.Phase == ESessionPhase.Lobby;

        public SessionHost(NetworkManager networkManager, SessionConfig sessionConfig, 
                           SessionStateProvider sessionStateProvider, PlayerRegistry registry, LevelLoadCoordinator loadCoordinator) 
        {
            this.networkManager = networkManager;
            this.sessionConfig = sessionConfig;
            this.sessionStateProvider = sessionStateProvider;
            this.registry = registry;
            this.loadCoordinator = loadCoordinator;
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

        public void StartGame()
        {
            if (!CanStartGame)
                return;

            loadCoordinator.LoadGame();
        }
    }
}
