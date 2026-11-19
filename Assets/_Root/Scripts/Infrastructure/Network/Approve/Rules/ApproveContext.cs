
namespace Core.Network.Approve.Rules
{
    public readonly struct ApproveContext
    {
        public ulong ClientId { get; }
        public ConnectionPayload Payload { get; }

        public ApproveContext(ulong clientId, ConnectionPayload payload) { ClientId = clientId; Payload = payload; }

    }
}
