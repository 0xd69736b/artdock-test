using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Network.Session
{
    [RequireComponent(typeof(NetworkObject))]
    public class SessionNetworkState : NetworkBehaviour
    {
        private readonly NetworkVariable<ESessionPhase> phase = new NetworkVariable<ESessionPhase>(ESessionPhase.Lobby);
        private NetworkList<NetworkPlayerEntry> players;
        private SessionStateProvider sessionStateProvider;

        public ESessionPhase Phase => phase.Value;
        public int PlayerCount => players.Count;
        public NetworkPlayerEntry GetPlayer(int index) => players[index];

        [Inject]
        public void Construct(SessionStateProvider sessionStateProvider)
        {
            this.sessionStateProvider = sessionStateProvider;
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
                players.Add(entry);
            else if (!players[index].Equals(entry)) 
                    players[index] = entry;
        }

        public void RemovePlayer(ulong clientId)
        {
            if (!IsServer) 
                return;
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

        private void OnPlayersChanged(NetworkListEvent<NetworkPlayerEntry> newList)
        {
            sessionStateProvider.Refresh();
        }
    }
}
