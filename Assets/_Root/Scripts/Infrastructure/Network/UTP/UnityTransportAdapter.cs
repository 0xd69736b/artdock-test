using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

namespace Core.Network.UTP
{
    public class UnityTransportAdapter : ITransportAdapter
    {
        private const string ANY_ADDRESS = "0.0.0.0";

        public NetworkTransport Transport { get => unityTransport; }
        public string AddressHint => "IP:port, e.g. 192.168.0.10:7777";

        private UnityTransport unityTransport;

        public UnityTransportAdapter(UnityTransport transport)
        {
            unityTransport = transport;
        }

        public bool TrySetupClient(string endpoint, out string error)
        {
            bool success = EndpointValidator.TryParseEndpoint(endpoint, out string address, out ushort port, out error);
            if (!success)
                return success;

            unityTransport.SetConnectionData(address, port);
            return success;
        }

        public bool TrySetupHost(string address, out string error)
        {
            bool success = EndpointValidator.TryParseHostPort(address, out ushort port, out error);
            if (!success)
                return success;
            unityTransport.SetConnectionData(ANY_ADDRESS, port);
            return success;
        }

        
    }
}
