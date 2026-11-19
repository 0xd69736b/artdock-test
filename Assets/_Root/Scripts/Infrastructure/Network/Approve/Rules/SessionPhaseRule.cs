
using Core.Network.Session;

namespace Core.Network.Approve.Rules
{
    public class SessionPhaseRule : IApproveRule
    {
        private readonly SessionStateProvider provider;

        public SessionPhaseRule(SessionStateProvider provider) 
        {
            this.provider = provider;
        }

        public bool Check(in ApproveContext context, out string reason)
        {
            reason = provider.IsActive && provider.Phase == ESessionPhase.Loading
                   ? DisconnectReasons.GAME_LOADING : string.Empty;
            return string.IsNullOrEmpty(reason);
        }
    }
}
