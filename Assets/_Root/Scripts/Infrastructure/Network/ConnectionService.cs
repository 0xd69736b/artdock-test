using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using Zenject;

namespace Core.Network
{

    public class ConnectionService : IInitializable, IDisposable
    {
        private const string ANY_ADDRESS = "0.0.0.0";

        private NetworkManager networkManager;
        private UnityTransport networkTransport;

        public ConnectionService(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            networkTransport = networkManager.GetComponentInChildren<UnityTransport>();
        }


        public void Dispose()
        {
            if (networkManager == null)
                return;

            networkManager.OnClientConnectedCallback -= OnClientConnectedCallback;
            networkManager.OnClientDisconnectCallback -= OnClientDisconnectCallback;
        }

        public void Initialize()
        {
            networkManager.OnClientConnectedCallback += OnClientConnectedCallback;
            networkManager.OnClientDisconnectCallback += OnClientDisconnectCallback;
        }

        private void OnClientDisconnectCallback(ulong clientId)
        {
            Debug.Log($"Disconnected client: {clientId}");
        }

        private void OnClientConnectedCallback(ulong clientId)
        {
            Debug.Log($"Connected client: {clientId}");
        }

        public bool Host(ushort port)
        {
            if (networkManager.IsListening)
                return false;

            networkTransport.SetConnectionData(ANY_ADDRESS, port);
            bool success = networkManager.StartHost();
            if(success)
                Debug.Log($"Started host at {ANY_ADDRESS}:{port}");
            else
                Debug.LogWarning($"Failed to start host at port {port}");
            return success;
        }

        public bool Join(string address, ushort port)
        {
            if (networkManager.IsListening)
                return false;

            networkTransport.SetConnectionData(address, port);
            bool success = networkManager.StartClient();
            if (success)
                Debug.Log($"Started client at {address}:{port}");
            else
                Debug.LogWarning($"Failed to start client at {address}:{port}");
            return success;
        }

        public void Disconnect()
        {
            networkManager.Shutdown();
        }
    }

}