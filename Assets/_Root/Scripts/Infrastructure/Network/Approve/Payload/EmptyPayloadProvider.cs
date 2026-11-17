using System;

namespace Core.Network.Approve.Payload
{
    public class EmptyPayloadProvider : IConnectionPayloadProvider
    {
        public byte[] Create()
        {
            return Array.Empty<byte>();
        }
    }
}
