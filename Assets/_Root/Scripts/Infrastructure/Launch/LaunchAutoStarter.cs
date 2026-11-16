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

            if (string.IsNullOrEmpty(options.Address))
            {
                Debug.LogError($"[Launch] -mode {options.Mode} requires -address.");
                return;
            }

            switch (options.Mode)
            {
                case LaunchMode.Host:
                    connectionService.Host(options.Address);
                    break;

                case LaunchMode.Client:
                    connectionService.Join(options.Address);
                    break;
            }
        }
    }

}
