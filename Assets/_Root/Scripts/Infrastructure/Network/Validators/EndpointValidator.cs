using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace Core.Network.UTP
{

    public static class EndpointValidator
    {
        public const string LOOPBACK_ADDRESS = "127.0.0.1";

        private const string LOCALHOST = "localhost";
        private const int IPV4_PARTS = 4;

        /// <summary>Port 0 is rejected: the OS would pick a random port and clients could not find the host.</summary>
        public static bool TryParsePort(string text, out ushort port, out string error)
        {
            if (!ushort.TryParse(text?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out port) || port == 0)
            {
                port = 0;
                error = $"Invalid port '{text}'. Enter a number from 1 to 65535.";
                return false;
            }

            error = null;
            return true;
        }

        /// <summary>
        /// Accepts a dotted IPv4 address or "localhost". Unity Transport cannot resolve host names, so
        /// "localhost" is replaced with the loopback address. IPv6 is rejected because the host listens
        /// on the IPv4 any-address only.
        /// </summary>
        public static bool TryParseJoinAddress(string text, out string address, out string error)
        {
            address = null;
            string value = text?.Trim();

            if (string.Equals(value, LOCALHOST, StringComparison.OrdinalIgnoreCase))
                value = LOOPBACK_ADDRESS;

            // IPAddress.TryParse also accepts short forms like "1" (= 0.0.0.1), so require all four parts.
            bool isIpv4 = !string.IsNullOrEmpty(value)
                && value.Split('.').Length == IPV4_PARTS
                && IPAddress.TryParse(value, out IPAddress ip)
                && ip.AddressFamily == AddressFamily.InterNetwork
                && !ip.Equals(IPAddress.Any);

            if (!isIpv4)
            {
                error = $"Invalid address '{text}'. Enter the host's IPv4 address, e.g. 192.168.0.10.";
                return false;
            }

            address = value;
            error = null;
            return true;
        }

        public static bool TryParseEndpoint(string text, out string address, out ushort port, out string error)
        {
            address = null;
            port = 0;

            string value = text?.Trim();
            int separator = value?.LastIndexOf(':') ?? -1;

            if (separator <= 0 || separator == value.Length - 1)
            {
                error = $"Invalid endpoint '{text}'. Use IP:port, e.g. 192.168.0.10:7777.";
                return false;
            }

            return TryParseJoinAddress(value.Substring(0, separator), out address, out error) &&
                   TryParsePort(value.Substring(separator + 1), out port, out error);
        }

        /// <summary>The host only needs a port, so "IP:port", ":port" and "port" are all accepted.</summary>
        public static bool TryParseHostPort(string text, out ushort port, out string error)
        {
            string value = text?.Trim() ?? string.Empty;
            int separator = value.LastIndexOf(':');
            return TryParsePort(separator >= 0 ? value.Substring(separator + 1) : value, out port, out error);
        }
    }

}
