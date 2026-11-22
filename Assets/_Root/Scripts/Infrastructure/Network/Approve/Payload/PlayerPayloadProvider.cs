using Core.Infrastructure.Launch;

namespace Core.Network.Approve.Payload
{
    public sealed class PlayerPayloadProvider : IConnectionPayloadProvider
    {
        private readonly LocalPlayerProfile profile;
        private readonly BuildInfo buildInfo;

        public PlayerPayloadProvider(LocalPlayerProfile profile, BuildInfo buildInfo)
        {
            this.profile = profile;
            this.buildInfo = buildInfo;
        }

        public byte[] Create()
        {
            ConnectionPayload payload = new ConnectionPayload()
            {
                PlayerName = profile.Name,
                PlayerId = profile.PlayerId,
                BuildVersion = buildInfo.Version
            };

            return payload.ToBytes();
        }
    }

}
