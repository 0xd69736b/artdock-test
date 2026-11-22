using Newtonsoft.Json;
using System.Text;

namespace Core.Network
{
    /// <summary>What a client sends with its connection request</summary>
    public sealed class ConnectionPayload
    {
        public const int MAX_BYTES = 256;
        public const int MAX_FIELD_LENGTH = 64;

        public string PlayerName { get; set; }
        public string PlayerId { get; set; }
        public string BuildVersion { get; set; }

        public byte[] ToBytes() => Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(this));

        public static bool TryParse(byte[] data, out ConnectionPayload payload, out string error)
        {
            payload = null;

            if (data == null || data.Length == 0) 
            { 
                error = "empty payload"; 
                return false; 
            }

            if (data.Length > MAX_BYTES) 
            { 
                error = $"payload is {data.Length} bytes, max {MAX_BYTES}"; 
                return false; 
            }

            try
            {
                payload = JsonConvert.DeserializeObject<ConnectionPayload>(Encoding.UTF8.GetString(data));
            }
            catch (JsonException e)
            {
                error = e.Message;
                return false;
            }

            if (payload == null) 
            { 
                error = "payload is null"; 
                return false; 
            }

            if (!IsValidField(payload.PlayerId)) 
            { 
                error = "invalid player id"; 
                return false; 
            }

            if (!IsValidField(payload.BuildVersion)) 
            { 
                error = "invalid build version"; 
                return false; 
            }

            error = null;
            return true;
        }

        private static bool IsValidField(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.Length <= MAX_FIELD_LENGTH;
        }
    }
}