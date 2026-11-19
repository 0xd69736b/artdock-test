
namespace Core.Network.Approve.Payload
{
    public sealed class NamePayloadProvider : IConnectionPayloadProvider
    {
        private readonly LocalPlayerProfile profile;

        public NamePayloadProvider(LocalPlayerProfile profile)
        {
            this.profile = profile;
        }

        public byte[] Create()
        {
            return new ConnectionPayload { PlayerName = profile.Name }.ToBytes();
        }
    }
}