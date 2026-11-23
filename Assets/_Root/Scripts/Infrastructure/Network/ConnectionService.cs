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
        private bool wasConnected;
        // Reason the host sent over RPC before removing us; survives lag, unlike the disconnect reason.
        private string hostNotice;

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
            Application.quitting -= OnQuitting;
        }

        

        public void Initialize()
        {
            networkManager.OnClientConnectedCallback += OnClientConnectedCallback;
            networkManager.OnClientDisconnectCallback += OnClientDisconnectCallback;
            networkManager.OnClientStopped += OnClientStopped;
            networkManager.NetworkConfig.NetworkTransport = transport.Transport;
            Application.quitting += OnQuitting;
        }

        private void OnQuitting()
        {
            leavingByUser = true;
        }

        private void OnClientStopped(bool isHost)
        {
            SetState(EConnectionState.Offline);
        }

        private void OnClientDisconnectCallback(ulong clientId)
        {
            Debug.Log($"Disconnected client: {clientId} [{networkManager.DisconnectEvent}] {networkManager.DisconnectReason}");

            if (networkManager.IsServer)
                return;   // host: a remote client left, the approval handler updates the registry

            if (!string.IsNullOrEmpty(hostNotice))
                LastDisconnectReason = hostNotice;
            else
                LastDisconnectReason = leavingByUser ? string.Empty : ResolveReason();
        }

        private void OnClientConnectedCallback(ulong clientId)
        {
            if (networkManager.LocalClientId == clientId)
            {
                wasConnected = true;
                SetState(EConnectionState.Connected);
            }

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
            wasConnected = false;
            leavingByUser = false;
            LastDisconnectReason = string.Empty;
            hostNotice = string.Empty;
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

        private string ResolveReason()
        {
            string reason = networkManager.DisconnectReason;
            if (DisconnectReasons.IsSentByHost(reason))
                return reason;

            if (!wasConnected)
                return networkManager.DisconnectEvent == NetworkTransport.DisconnectEvents.ClosedByRemote
                     ? DisconnectReasons.REJECTED            // host closed us before approval; its reason was lost
                     : DisconnectReasons.CONNECTION_FAILED;  // never reached the host

            return networkManager.DisconnectEvent == NetworkTransport.DisconnectEvents.ClosedByRemote
                 ? DisconnectReasons.HOST_LEFT
                 : DisconnectReasons.CONNECTION_LOST;
        }

        /// <summary>The host asked us to leave (kick): remember why, then disconnect ourselves.</summary>
        public void LeaveByHostRequest(string reason)
        {
            if (networkManager.IsServer)
                return;

            Debug.Log($"[Connection] Host asked to leave: {reason}");
            hostNotice = reason;
            networkManager.Shutdown();
        }
    }

}