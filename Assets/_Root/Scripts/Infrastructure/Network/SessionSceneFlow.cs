using Core.Infrastructure;
using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Core.Network
{

    public sealed class SessionSceneFlow : IInitializable, IDisposable
    {
        private readonly ConnectionService connectionService;
        private readonly NetworkManager networkManager;
        private readonly SceneLoaderService sceneLoader;

        public SessionSceneFlow(ConnectionService connectionService, NetworkManager networkManager, SceneLoaderService sceneLoader)
        {
            this.connectionService = connectionService;
            this.networkManager = networkManager;
            this.sceneLoader = sceneLoader;
        }

        public void Initialize()
        {
            connectionService.StateChanged += OnStateChanged;
        }

        public void Dispose()
        {
            connectionService.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(EConnectionState state)
        {
            switch (state)
            {
                case EConnectionState.Connected:
                    if(networkManager.IsServer)
                        LoadLobby();
                    break;

                case EConnectionState.Offline:
                    if (!IsInMenu())
                        sceneLoader.LoadScene(SceneConstants.MENU_SCENE_NAME, null);
                    break;
            }
        }

        private void LoadLobby()
        {
            SceneEventProgressStatus status = networkManager.SceneManager.LoadScene(SceneConstants.LOBBY_SCENE_NAME, LoadSceneMode.Single);

            if (status != SceneEventProgressStatus.Started)
                Debug.LogError($"[Scenes] Could not load {SceneConstants.LOBBY_SCENE_NAME}: {status}");
        }

        private bool IsInMenu()
        {
            return SceneManager.GetActiveScene().name == SceneConstants.MENU_SCENE_NAME;
        }
    }
}