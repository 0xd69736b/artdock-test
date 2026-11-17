using Core.Network.Config;

namespace Core.Network.Approve.Rules
{
    public class MaxPlayersRule : IApproveRule
    {
        private readonly PlayerRegistry registry;
        private readonly SessionConfig config;

        public MaxPlayersRule(PlayerRegistry registry, SessionConfig config) { this.registry = registry; this.config = config; }

        public bool Check(in ApproveContext context, out string reason)
        {
            reason = registry.Count >= config.MaxPlayers ? DisconnectReasons.SERVER_FULL : string.Empty;
            return string.IsNullOrEmpty(reason);
        }

    }
}
