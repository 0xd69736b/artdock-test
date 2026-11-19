using Newtonsoft.Json;
using System.Text;

namespace Core.Network
{
    /// <summary>What a client sends with its connection request</summary>
    public sealed class ConnectionPayload
    {
        public const int MAX_BYTES = 256;

        public string PlayerName { get; set; }

        public byte[] ToBytes() => Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(this));

        public static bool TryParse(byte[] data, out ConnectionPayload payload, out string error)
        {
            payload = null;

            if (data == null || data.Length == 0) { error = "empty payload"; return false; }
            if (data.Length > MAX_BYTES) { error = $"payload is {data.Length} bytes, max {MAX_BYTES}"; return false; }

            try
            {
                payload = JsonConvert.DeserializeObject<ConnectionPayload>(Encoding.UTF8.GetString(data));
            }
            catch (JsonException e)
            {
                error = e.Message;
                return false;
            }

            error = payload == null ? "payload is null" : null; 
            return payload != null;
        }
    }
}