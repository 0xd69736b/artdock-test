using Core.Network.Config;
using Core.Network.Levels;
using Core.Network.Lobby;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Network.Session
{
    public class SessionHost : IInitializable, IDisposable, ILobbyController, ISessionModeration, ITickable
    {
        // A kicked client leaves by itself; one that is still here after this is disconnected by force.
        private const float KICK_GRACE_SECONDS = 3f;

        private readonly NetworkManager networkManager;
        private readonly SessionConfig sessionConfig;
        private readonly SessionStateProvider sessionStateProvider;
        private readonly PlayerRegistry registry;
        private readonly LevelLoadCoordinator loadCoordinator;

        private readonly Dictionary<ulong, float> pendingKicks = new Dictionary<ulong, float>();
        private readonly List<ulong> expiredKicks = new List<ulong>();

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
            pendingKicks.Remove(clientId);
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

        public bool CanKick(ulong clientId)
        {
            return networkManager.IsHost && clientId != NetworkManager.ServerClientId
                                         && networkManager.ConnectedClients.ContainsKey(clientId)
                                         && !pendingKicks.ContainsKey(clientId);
        }

        public void Kick(ulong clientId)
        {
            if (!CanKick(clientId) || !sessionStateProvider.IsActive)
                return;

            Debug.Log($"[Session] Host kicks client {clientId}");
            sessionStateProvider.State.NotifyKicked(clientId);
            pendingKicks[clientId] = Time.unscaledTime + KICK_GRACE_SECONDS;
        }

        public void Tick()
        {
            if (pendingKicks.Count == 0)
                return;

            expiredKicks.Clear();
            foreach (KeyValuePair<ulong, float> kick in pendingKicks)
                if (Time.unscaledTime >= kick.Value)
                    expiredKicks.Add(kick.Key);

            foreach (ulong clientId in expiredKicks)
            {
                pendingKicks.Remove(clientId);
                if (networkManager.ConnectedClients.ContainsKey(clientId))
                {
                    Debug.Log($"[Session] Client {clientId} ignored the kick; disconnecting");
                    networkManager.DisconnectClient(clientId, DisconnectReasons.KICKED);
                }
            }
        }
    }
}
