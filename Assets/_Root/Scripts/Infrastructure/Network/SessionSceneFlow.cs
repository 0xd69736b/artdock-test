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
            LoadNetworkScene(SceneConstants.LOBBY_SCENE_NAME);
        }

        private bool IsInMenu()
        {
            return SceneManager.GetActiveScene().name == SceneConstants.MENU_SCENE_NAME;
        }

        public bool LoadGame()
        {
            return LoadNetworkScene(SceneConstants.GAME_SCENE_NAME);
        }

        private bool LoadNetworkScene(string scene)
        {
            SceneEventProgressStatus status = networkManager.SceneManager.LoadScene(scene, LoadSceneMode.Single);

            if (status != SceneEventProgressStatus.Started)
                Debug.LogError($"[Scenes] Could not load {scene}: {status}");

            return status == SceneEventProgressStatus.Started;
        }
    }
}