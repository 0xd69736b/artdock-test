using Core.Network.Approve.Payload;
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
        private IConnectionPayloadProvider payloadProvider;
        private bool leavingByUser;

        public EConnectionState State { get; private set; } = EConnectionState.Offline;
        public string LastDisconnectReason { get; private set; } = string.Empty;
        public event Action<EConnectionState> StateChanged;
        public string AddressHint => transport.AddressHint;

        public ConnectionService(NetworkManager networkManager, ITransportAdapter transport, IConnectionPayloadProvider payloadProvider)
        {
            this.networkManager = networkManager;
            this.transport = transport;
            this.payloadProvider = payloadProvider;
        }


        public void Dispose()
        {
            StateChanged = null;

            if (networkManager == null)
                return;

            networkManager.OnClientConnectedCallback -= OnClientConnectedCallback;
            networkManager.OnClientDisconnectCallback -= OnClientDisconnectCallback;
            networkManager.OnClientStopped -= OnClientStopped;
        }

        

        public void Initialize()
        {
            networkManager.OnClientConnectedCallback += OnClientConnectedCallback;
            networkManager.OnClientDisconnectCallback += OnClientDisconnectCallback;
            networkManager.OnClientStopped += OnClientStopped;
            networkManager.NetworkConfig.NetworkTransport = transport.Transport;
        }

        private void OnClientStopped(bool isHost)
        {
            SetState(EConnectionState.Offline);
        }

        private void OnClientDisconnectCallback(ulong clientId)
        {
            Debug.Log($"Disconnected client: {clientId}");

            if (networkManager.IsServer)
                return;   // host: a remote client left, the approval handler updates the registry

            if (leavingByUser)
                LastDisconnectReason = string.Empty;

            else
                LastDisconnectReason = string.IsNullOrEmpty(networkManager.DisconnectReason)
                    ? DisconnectReasons.CONNECTION_FAILED   // timeout, no host at the address
                    : networkManager.DisconnectReason;      // server_full, invalid_payload, kicked etc.
        }

        private void OnClientConnectedCallback(ulong clientId)
        {
            if (networkManager.LocalClientId == clientId)
                SetState(EConnectionState.Connected);

            Debug.Log($"Connected client: {clientId}");
        }

        public bool Host(string address, out string error)
        {
            if (networkManager.IsListening)
            {
                error = "Already started";
                return false;
            }

            bool success = transport.TrySetupHost(address, out error);
            if(!success)
            {
                Debug.LogError(error);
                return false;
            }

            BeginConnecting();

            success = networkManager.StartHost();
            if (success)
                Debug.Log($"Started host at address: {address}");
            else
            {
                SetState(EConnectionState.Offline);
                error = $"Failed to start host at address: {address}";
                Debug.LogWarning(error);
            }

            return success;
        }

        public bool Join(string address, out string error)
        {
            if (networkManager.IsListening)
            {
                error = "Already connected";
                return false;
            }


            bool success = transport.TrySetupClient(address, out error);
            if (!success)
            {
                Debug.LogError(error);
                return false;
            }

            BeginConnecting();

            success = networkManager.StartClient();
            if (success)
                Debug.Log($"Started client at address: {address}");
            else
            {
                SetState(EConnectionState.Offline);
                error = $"Failed to start client at address {address}";
                Debug.LogWarning(error);
            }            

            return success;
        }

        private void BeginConnecting()
        {
            leavingByUser = false;
            LastDisconnectReason = string.Empty;
            networkManager.NetworkConfig.ConnectionData = payloadProvider.Create();
            SetState(EConnectionState.Connecting);
        }

        public void Disconnect()
        {
            leavingByUser = true;
            networkManager.Shutdown();
        }

        private void SetState(EConnectionState state)
        {
            if (State == state)
                return;

            State = state;
            StateChanged?.Invoke(state);
        }
    }

}