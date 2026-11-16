using System;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Network
{

    public class ConnectionService : IInitializable, IDisposable
    {

        private NetworkManager networkManager;
        private ITransportAdapter transport;

        public string AddressHint => transport.AddressHint;

        public ConnectionService(NetworkManager networkManager, ITransportAdapter transport)
        {
            this.networkManager = networkManager;
            this.transport = transport;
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
            networkManager.NetworkConfig.NetworkTransport = transport.Transport;
        }

        private void OnClientDisconnectCallback(ulong clientId)
        {
            Debug.Log($"Disconnected client: {clientId}");
        }

        private void OnClientConnectedCallback(ulong clientId)
        {
            Debug.Log($"Connected client: {clientId}");
        }

        public bool Host(string address)
        {
            if (networkManager.IsListening)
                return false;

            bool success = transport.TrySetupHost(address, out string error);
            if(!success)
            {
                Debug.LogError(error);
                return false;
            }

            success = networkManager.StartHost();
            if(success)
                Debug.Log($"Started host at address: {address}");
            else
                Debug.LogWarning($"Failed to start host at address: {address}");
            return success;
        }

        public bool Join(string address)
        {
            if (networkManager.IsListening)
                return false;

            bool success = transport.TrySetupClient(address, out string error);
            if (!success)
            {
                Debug.LogError(error);
                return false;
            }
            success = networkManager.StartClient();
            if (success)
                Debug.Log($"Started client at address: {address}");
            else
                Debug.LogWarning($"Failed to start client at address {address}");
            return success;
        }

        public void Disconnect()
        {
            networkManager.Shutdown();
        }
    }

}