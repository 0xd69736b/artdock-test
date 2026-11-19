
namespace Core.Network.Approve.Rules
{

    public class PlayerNameRule : IApproveRule
    {
        public bool Check(in ApproveContext context, out string reason)
        {
            bool valid = PlayerNameValidator.TryNormalize(context.Payload.PlayerName, out _, out _);
            reason = valid ? string.Empty : DisconnectReasons.INVALID_NAME;
            return valid;
        }
    }

}