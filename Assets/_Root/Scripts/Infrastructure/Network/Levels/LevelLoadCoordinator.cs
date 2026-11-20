using Core.Network.Config;
using Core.Network.Session;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Core.Network.Levels
{
    public class LevelLoadCoordinator : ILevelLoadEvents, IDisposable
    {
        private NetworkSceneManager sceneManager;
        private readonly NetworkManager networkManager;
        private readonly SessionStateProvider provider;
        private readonly SessionSceneFlow sceneFlow;
        private readonly SessionConfig sessionConfig;
        private readonly List<ulong> timedOut = new List<ulong>();

        public event Action LevelReady;

        public LevelLoadCoordinator(NetworkManager networkManager, SessionStateProvider provider,
                                    SessionSceneFlow sceneFlow, SessionConfig sessionConfig)
        {
            this.networkManager = networkManager;
            this.provider = provider;
            this.sceneFlow = sceneFlow;
            this.sessionConfig = sessionConfig;
        }

        public bool LoadGame()
        {
            if (!networkManager.IsServer || !provider.IsActive) return false;

            StopTracking();
            networkManager.NetworkConfig.LoadSceneTimeOut = sessionConfig.SceneLoadTimeout;
            sceneManager = networkManager.SceneManager;
            sceneManager.OnSceneEvent += OnSceneEvent;

            if (!sceneFlow.LoadGame()) { StopTracking(); return false; }

            provider.State.SetPhase(ESessionPhase.Loading);
            Debug.Log($"[Loading] Loading Game for {networkManager.ConnectedClientsIds.Count} players");
            return true;
        }

        private void OnSceneEvent(SceneEvent e)
        {
            if (e.SceneName != SceneConstants.GAME_SCENE_NAME) 
                return;

            if (e.SceneEventType == SceneEventType.LoadComplete)
                Debug.Log($"[Loading] Client {e.ClientId} loaded");
            else if (e.SceneEventType == SceneEventType.LoadEventCompleted)
                Complete(e.ClientsThatCompleted);
        }

        private void Complete(List<ulong> completed)
        {
            StopTracking();

            timedOut.Clear();

            foreach (ulong id in networkManager.ConnectedClientsIds)
                if (id != NetworkManager.ServerClientId && !completed.Contains(id))
                    timedOut.Add(id);

            foreach (ulong id in timedOut)
            {
                Debug.LogWarning($"[Loading] Client {id} did not load in time");
                networkManager.DisconnectClient(id, DisconnectReasons.LOADING_TIMEOUT);
            }

            if (provider.IsActive) provider.State.SetPhase(ESessionPhase.InGame);
            Debug.Log("[Loading] Everyone loaded Game");
            LevelReady?.Invoke();
        }

        private void StopTracking()
        {
            if (sceneManager != null) 
                sceneManager.OnSceneEvent -= OnSceneEvent;

            sceneManager = null;
        }

        public void Dispose()
        {
            StopTracking();
        }
    }
}
