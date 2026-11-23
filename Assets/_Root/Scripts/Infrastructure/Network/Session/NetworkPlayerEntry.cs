using System;
using Unity.Collections;
using Unity.Netcode;

namespace Core.Network.Session
{
    public struct NetworkPlayerEntry : INetworkSerializable, IEquatable<NetworkPlayerEntry>
    {
        public ulong ClientId;
        public FixedString64Bytes Name;
        public ushort PingMs;
        public byte ColorIndex;

        public NetworkPlayerEntry(ulong clientId, string name)
        {
            ClientId = clientId;
            Name = default;
            Name.CopyFromTruncated(name ?? string.Empty);
            PingMs = 0;
            ColorIndex = 0;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> s) where T : IReaderWriter
        {
            s.SerializeValue(ref ClientId);
            s.SerializeValue(ref Name);
            s.SerializeValue(ref PingMs);
            s.SerializeValue(ref ColorIndex);
        }

        public bool Equals(NetworkPlayerEntry other)
        {
            return ClientId == other.ClientId && Name.Equals(other.Name) && PingMs == other.PingMs && ColorIndex == other.ColorIndex;
        }

        public override bool Equals(object obj)
        {
            return obj is NetworkPlayerEntry other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ClientId, Name, PingMs, ColorIndex);
        }
    }
}
