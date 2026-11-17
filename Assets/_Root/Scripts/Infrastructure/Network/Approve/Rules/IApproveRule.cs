
namespace Core.Network.Approve.Rules
{
    public interface IApproveRule
    {
        bool Check(in ApproveContext context, out string reason);
    }
}
