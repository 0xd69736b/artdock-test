using Core.Network;
using UnityEngine;

namespace Core.Infrastructure.Launch
{

    /// <summary>
    /// Applies <c>-mode host|client</c> from the command line. Runs once per process: after a
    /// disconnect the player returns to the menu, and it must not reconnect on its own.
    /// </summary>
    public sealed class LaunchAutoStarter
    {
        private const string DEFAULT_PORT = "7777";

        private readonly LaunchOptions options;
        private readonly ConnectionService connectionService;
        private bool consumed;

        public LaunchAutoStarter(LaunchOptions options, ConnectionService connectionService)
        {
            this.options = options;
            this.connectionService = connectionService;
        }

        public void TryAutoStart()
        {
            if (consumed)
                return;
            consumed = true;

            if (options.Mode == LaunchMode.Menu)
                return;

            Debug.Log($"[Launch] {options}");

            if (!EndpointValidator.TryParsePort(options.Port ?? DEFAULT_PORT, out ushort port, out string error))
            {
                Debug.LogError($"[Launch] Ignored -mode {options.Mode}: {error}");
                return;
            }

            switch (options.Mode)
            {
                case LaunchMode.Host:
                    connectionService.Host(port);
                    break;

                case LaunchMode.Client:
                    string rawAddress = options.Address ?? EndpointValidator.LOOPBACK_ADDRESS;
                    if (!EndpointValidator.TryParseJoinAddress(rawAddress, out string address, out error))
                    {
                        Debug.LogError($"[Launch] Ignored -mode {options.Mode}: {error}");
                        return;
                    }
                    connectionService.Join(address, port);
                    break;
            }
        }
    }

}
