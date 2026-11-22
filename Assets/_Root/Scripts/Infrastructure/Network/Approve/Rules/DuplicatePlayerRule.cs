namespace Core.Network.Approve.Rules
{
    public class DuplicatePlayerRule : IApproveRule
    {
        private readonly PlayerRegistry registry;

        public DuplicatePlayerRule(PlayerRegistry registry)
        {
            this.registry = registry;
        }

        public bool Check(in ApproveContext context, out string reason)
        {
            reason = registry.ContainsPlayerId(context.Payload.PlayerId)
                   ? DisconnectReasons.DUPLICATE_PLAYER
                   : string.Empty;
            return string.IsNullOrEmpty(reason);
        }
    }
}