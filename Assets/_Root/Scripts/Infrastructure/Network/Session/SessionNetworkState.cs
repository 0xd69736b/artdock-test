using Core.Network.Config;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Network.Session
{
    [RequireComponent(typeof(NetworkObject))]
    public class SessionNetworkState : NetworkBehaviour
    {
        private const int PING_CHANGE_THRESHOLD_MS = 2;

        private readonly NetworkVariable<ESessionPhase> phase = new NetworkVariable<ESessionPhase>(ESessionPhase.Lobby);
        private NetworkList<NetworkPlayerEntry> players;
        private SessionStateProvider sessionStateProvider;
        private ConnectionService connectionService;
        private readonly Dictionary<ulong, float> nextColorChange = new Dictionary<ulong, float>();
        private SessionConfig sessionConfig;

        public ESessionPhase Phase => phase.Value;
        public int PlayerCount => players.Count;
        public NetworkPlayerEntry GetPlayer(int index) => players[index];

        [Inject]
        public void Construct(SessionStateProvider sessionStateProvider, ConnectionService connectionService, SessionConfig sessionConfig)
        {
            this.sessionStateProvider = sessionStateProvider;
            this.connectionService = connectionService;
            this.sessionConfig = sessionConfig;
        }

        private void Awake()
        {
            players = new NetworkList<NetworkPlayerEntry>();
        }

        public override void OnNetworkSpawn()
        {
            phase.OnValueChanged += OnPhaseChanged;
            players.OnListChanged += OnPlayersChanged;
            sessionStateProvider.Attach(this);
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhaseChanged;
            players.OnListChanged -= OnPlayersChanged;
            sessionStateProvider.Detach(this);
        }


        // ---- host only ----
        public void SetPhase(ESessionPhase value) 
        { 
            if (IsServer) 
                phase.Value = value; 
        }

        public void AddOrUpdatePlayer(ulong clientId, string name)
        {
            if (!IsServer) 
                return;

            var entry = new NetworkPlayerEntry(clientId, name);
            int index = IndexOf(clientId);
            if (index < 0)
            {
                entry.ColorIndex = (byte)(clientId % (ulong)sessionConfig.PlayerColorCount);
                players.Add(entry);
                return;
            }

            entry.PingMs = players[index].PingMs;
            entry.ColorIndex = players[index].ColorIndex;
            if (!players[index].Equals(entry))
                players[index] = entry;
        }

        public void RemovePlayer(ulong clientId)
        {
            if (!IsServer) 
                return;
            nextColorChange.Remove(clientId);
            int index = IndexOf(clientId);
            if (index >= 0) 
                players.RemoveAt(index);
        }

        private int IndexOf(ulong clientId) 
        {
            for(int i = 0; i < players.Count; ++i)
            {
                if (players[i].ClientId == clientId)
                    return i;
            }

            return -1;
        }

        private void OnPhaseChanged(ESessionPhase oldPhase, ESessionPhase newPhase)
        {
            sessionStateProvider.Refresh();
        }

        private void OnPlayersChanged(NetworkListEvent<NetworkPlayerEntry> change)
        {
            // Value = an existing entry changed (ping); only joins and leaves are worth a log line.
            sessionStateProvider.Refresh(change.Type != NetworkListEvent<NetworkPlayerEntry>.EventType.Value);
        }

        public void SetPing(ulong clientId, int pingMs)
        {
            if (!IsServer)
                return;

            int index = IndexOf(clientId);
            if (index < 0)
                return;

            NetworkPlayerEntry entry = players[index];
            ushort clamped = (ushort)Mathf.Clamp(pingMs, 0, ushort.MaxValue);
            if (Mathf.Abs(entry.PingMs - clamped) < PING_CHANGE_THRESHOLD_MS)
                return;

            entry.PingMs = clamped;
            players[index] = entry;
        }

        /// <summary>Tells one client it is kicked. Unlike a disconnect reason, an RPC survives lag and loss.</summary>
        public void NotifyKicked(ulong clientId)
        {
            if (IsServer)
                KickedRpc(RpcTarget.Single(clientId, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.SpecifiedInParams)]
        private void KickedRpc(RpcParams rpcParams = default)
        {
            connectionService.LeaveByHostRequest(DisconnectReasons.KICKED);
        }

        /// <summary>Any peer: asks the host to switch the caller to the next color.</summary>
        public void RequestNextColor()
        {
            RequestNextColorRpc();
        }

        [Rpc(SendTo.Server)]
        private void RequestNextColorRpc(RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            float now = Time.unscaledTime;
            if (nextColorChange.TryGetValue(sender, out float allowedAt) && now < allowedAt)
                return;   // cooldown

            int index = IndexOf(sender);
            if (index < 0)
                return;

            nextColorChange[sender] = now + sessionConfig.ColorChangeCooldown;
            NetworkPlayerEntry entry = players[index];
            entry.ColorIndex = (byte)((entry.ColorIndex + 1) % sessionConfig.PlayerColorCount);
            players[index] = entry;
            Debug.Log($"[Session] Client {sender} changed color to {entry.ColorIndex}");
        }

    }
}
