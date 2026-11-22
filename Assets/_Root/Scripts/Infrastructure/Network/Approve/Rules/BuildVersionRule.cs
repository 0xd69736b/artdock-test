using Core.Infrastructure.Launch;

namespace Core.Network.Approve.Rules
{
    public class BuildVersionRule : IApproveRule
    {
        private readonly BuildInfo buildInfo;

        public BuildVersionRule(BuildInfo buildInfo)
        {
            this.buildInfo = buildInfo;
        }

        public bool Check(in ApproveContext context, out string reason)
        {
            reason = context.Payload.BuildVersion == buildInfo.Version
                   ? string.Empty
                   : DisconnectReasons.VERSION_MISMATCH;
            return string.IsNullOrEmpty(reason);
        }
    }
}
