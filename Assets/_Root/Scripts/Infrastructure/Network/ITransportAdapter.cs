using Unity.Netcode;

namespace Core.Network
{
    public interface ITransportAdapter
    {
        NetworkTransport Transport { get; }
        /// Each transport has its own address format; see AddressHint
        string AddressHint { get; }
        bool TrySetupHost(string address, out string error);
        bool TrySetupClient(string address, out string error);
    }

}