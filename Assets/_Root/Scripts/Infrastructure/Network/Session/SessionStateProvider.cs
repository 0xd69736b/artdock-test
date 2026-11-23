using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Core.Network.Session
{
    public class SessionStateProvider
    {
        public SessionNetworkState State { get; private set; }
        public bool IsActive => State != null;
        public ESessionPhase Phase => State != null ? State.Phase : ESessionPhase.Lobby;
        public IReadOnlyList<SessionPlayer> Players => players;
        public event System.Action Changed;

        private List<SessionPlayer> players = new List<SessionPlayer>();
        private readonly NetworkManager networkManager;

        public SessionStateProvider(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
        }

        public void Attach(SessionNetworkState state)
        {
            State = state;
            Refresh();
        }

        public void Detach(SessionNetworkState state)
        {
            if (State != state)
                return;

            State = null;
            players.Clear();
            Changed?.Invoke();
        }

        public void Refresh(bool logPlayers = true)
        {
            if(State == null) 
                return;

            players.Clear();
            for(int i = 0; i < State.PlayerCount; ++i)
            {
                NetworkPlayerEntry networkPlayer = State.GetPlayer(i);
                SessionPlayer player = new SessionPlayer(networkPlayer.ClientId, networkPlayer.Name.ToString(), 
                                                         NetworkManager.ServerClientId == networkPlayer.ClientId,
                                                         networkManager.LocalClientId == networkPlayer.ClientId,
                                                         networkPlayer.PingMs,
                                                         networkPlayer.ColorIndex);
                players.Add(player);

            }

            if(logPlayers)
                Debug.Log($"[Session] Players {players.Count}: {string.Join(", ", players.ConvertAll(p => p.Name))}");

            Changed?.Invoke();
        }

        public bool TryGetPlayer(ulong clientId, out SessionPlayer player)
        {
            for(int i = 0; i < players.Count; ++i)
            {
                if(players[i].ClientId == clientId)
                {
                    player = players[i];
                    return true;
                }
            }
            player = null;
            return false;
        }
    }
}
