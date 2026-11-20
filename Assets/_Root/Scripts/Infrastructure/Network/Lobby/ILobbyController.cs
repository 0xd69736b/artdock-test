
namespace Core.Network.Lobby
{
    public interface ILobbyController
    {
        bool CanStartGame { get; }

        void StartGame();
    }
}
