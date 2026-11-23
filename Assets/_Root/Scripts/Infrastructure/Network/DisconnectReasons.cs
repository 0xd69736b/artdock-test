
using System.Collections.Generic;

namespace Core.Network
{
    public static class DisconnectReasons
    {
        public const string SERVER_FULL = "server_full";
        public const string CONNECTION_FAILED = "connection_failed";
        public const string INVALID_PAYLOAD = "invalid_payload";
        public const string INVALID_NAME = "invalid_name";
        public const string LOADING_TIMEOUT = "loading_timeout";
        public const string GAME_LOADING = "game_loading";
        public const string HOST_LEFT = "host_left";
        public const string CONNECTION_LOST = "connection_lost";
        public const string VERSION_MISMATCH = "version_mismatch";
        public const string DUPLICATE_PLAYER = "duplicate_player";
        // Client-side fallback: the host closed the connection before approval and its reason was lost.
        public const string REJECTED = "rejected";
        public const string KICKED = "kicked";


        private static readonly HashSet<string> sentByHost = new HashSet<string> { SERVER_FULL, INVALID_PAYLOAD,
                                                                                   INVALID_NAME, LOADING_TIMEOUT,
                                                                                   GAME_LOADING, VERSION_MISMATCH,
                                                                                   DUPLICATE_PLAYER, KICKED };

        public static bool IsSentByHost(string reason)
        {
            return !string.IsNullOrEmpty(reason) && sentByHost.Contains(reason);
        }
    }
}
