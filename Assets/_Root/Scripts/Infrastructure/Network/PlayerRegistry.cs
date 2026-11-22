using System.Collections.Generic;

namespace Core.Network
{
    public readonly struct ConnectedPlayer
    {
        public ulong ClientId { get; }
        public string PlayerName { get; }
        public string PlayerId { get; }

        public ConnectedPlayer(ulong clientId, string playerName, string playerId)
        {
            ClientId = clientId;
            PlayerName = playerName;
            PlayerId = playerId;
        }
    }


    public class PlayerRegistry
    {
        private readonly Dictionary<ulong, ConnectedPlayer> players = new Dictionary<ulong, ConnectedPlayer>();

        public int Count => players.Count;

        public void Add(ConnectedPlayer player)
        {
            players[player.ClientId] = player;
        }

        public bool Remove(ulong clientId)
        { 
            return players.Remove(clientId);
        }

        public bool TryGet(ulong clientId, out ConnectedPlayer player)
        {
            return players.TryGetValue(clientId, out player);
        }

        public void Clear()
        {
            players.Clear();
        }

        public bool ContainsPlayerId(string playerId)
        {
            foreach (ConnectedPlayer player in players.Values)
            {
                if (player.PlayerId == playerId)
                    return true;
            }

            return false;
        }

    }
}
