
namespace Core.Network.Session
{
    public class SessionPlayer
    {
        public ulong ClientId { get; }
        public string Name { get; }
        public bool IsHost { get; }
        public bool IsLocal { get; }
        public int PingMs { get; }
        public byte ColorIndex { get; }

        public SessionPlayer(ulong clientId, string name, bool isHost, bool isLocal, int pingMs, byte colorIndex)
        {
            ClientId = clientId;
            Name = name;
            IsHost = isHost;
            IsLocal = isLocal;
            PingMs = pingMs;
            ColorIndex = colorIndex;
        }
    }
}
