namespace Core.Network.Session
{
    /// <summary>Host actions on other players, used by the player list.</summary>
    public interface ISessionModeration
    {
        bool CanKick(ulong clientId);
        void Kick(ulong clientId);
    }
}