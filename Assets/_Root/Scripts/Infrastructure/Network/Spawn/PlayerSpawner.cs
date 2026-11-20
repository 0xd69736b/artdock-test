using Core.Network.Levels;
using Core.Network.Session;
using System;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Network.Spawn
{
    public class PlayerSpawner: IInitializable, IDisposable
    {
        private const float OCCUPIED_RADIUS = 1.2f;

        private readonly NetworkManager networkManager;
        private readonly ILevelLoadEvents loadEvents;
        private readonly SessionStateProvider sessionStateProvider;
        private readonly NetworkObject playerPrefab;
        private readonly Transform[] spawnPoints;

        private int nextPoint;

        public PlayerSpawner(NetworkManager networkManager, ILevelLoadEvents loadEvents, 
                             SessionStateProvider sessionStateProvider, NetworkObject playerPrefab, Transform[] spawnPoints)
        {
            this.networkManager = networkManager;
            this.loadEvents = loadEvents;
            this.sessionStateProvider = sessionStateProvider;
            this.playerPrefab = playerPrefab;
            this.spawnPoints = spawnPoints;
        }

        public void Initialize()
        {
            if (!networkManager.IsServer) return;

            nextPoint = 0;
            loadEvents.LevelReady += SpawnMissing;
            networkManager.OnClientConnectedCallback += OnClientConnected;

            if (sessionStateProvider.Phase == ESessionPhase.InGame)
                SpawnMissing();
        }

        public void Dispose()
        {
            loadEvents.LevelReady -= SpawnMissing;
            if (networkManager != null)
                networkManager.OnClientConnectedCallback -= OnClientConnected;
        }

        private void OnClientConnected(ulong clientId)
        {
            if (sessionStateProvider.Phase == ESessionPhase.InGame)
                Spawn(clientId);
        }

        private void SpawnMissing()
        {
            foreach (ulong clientId in networkManager.ConnectedClientsIds)
                Spawn(clientId);
        }

        private void Spawn(ulong clientId)
        {
            if (!networkManager.ConnectedClients.TryGetValue(clientId, out NetworkClient client) || client.PlayerObject != null)
                return;

            Transform point = PickSpawnPoint();
            networkManager.SpawnManager.InstantiateAndSpawn(playerPrefab, clientId, destroyWithScene: true, isPlayerObject: true, 
                                                            position: point.position, rotation: point.rotation);
            Debug.Log($"[Players] Spawned avatar for client {clientId} at {point.name}");
        }


        private Transform PickSpawnPoint()
        {
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                Transform point = spawnPoints[(nextPoint + i) % spawnPoints.Length];
                if (!IsOccupied(point.position))
                {
                    nextPoint = (nextPoint + i + 1) % spawnPoints.Length;
                    return point;
                }
            }
            return spawnPoints[nextPoint++ % spawnPoints.Length];
        }

        private bool IsOccupied(Vector3 point)
        {
            foreach (NetworkClient client in networkManager.ConnectedClientsList)
            {
                NetworkObject player = client.PlayerObject;
                if (player != null && (player.transform.position - point).sqrMagnitude < OCCUPIED_RADIUS * OCCUPIED_RADIUS)
                    return true;
            }
            return false;
        }

    }
}
