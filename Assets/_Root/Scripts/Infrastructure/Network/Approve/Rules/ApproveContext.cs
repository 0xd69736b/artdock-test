
namespace Core.Network.Approve.Rules
{
    public readonly struct ApproveContext
    {
        public ulong ClientId { get; }
        public byte[] Payload { get; }

        public ApproveContext(ulong clientId, byte[] payload) { ClientId = clientId; Payload = payload; }

    }
}
