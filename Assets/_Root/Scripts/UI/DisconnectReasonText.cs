using Core.Network;

namespace Menu.UI
{
    public static class DisconnectReasonText
    {
        public static string ToMessage(string reason)
        {
            if (string.IsNullOrEmpty(reason))
                return string.Empty;

            return reason switch
            {
                DisconnectReasons.SERVER_FULL => "Session is full",
                DisconnectReasons.CONNECTION_FAILED => "Could not connect",
                DisconnectReasons.INVALID_PAYLOAD => "Incompatible client",
                DisconnectReasons.INVALID_NAME => "Invalid player name",
                DisconnectReasons.LOADING_TIMEOUT => "Took too long to load",
                DisconnectReasons.GAME_LOADING => "Game is loading, try again later",
                DisconnectReasons.HOST_LEFT => "Host left the session",
                DisconnectReasons.CONNECTION_LOST => "Connection to the host was lost",
                DisconnectReasons.VERSION_MISMATCH => "Different game version than the host",
                DisconnectReasons.DUPLICATE_PLAYER => "This player is already in the session",
                DisconnectReasons.REJECTED => "The host rejected the connection",
                DisconnectReasons.KICKED => "Kicked by the host",
                _ => $"Disconnected: {reason}",
            };
        }
    }

}