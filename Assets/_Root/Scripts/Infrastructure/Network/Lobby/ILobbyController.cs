
namespace Core.Network.Lobby
{
    interface ILobbyController
    {
        bool CanStartGame { get; }

        void StartGame();
    }
}
