using Core.Network;
using Core.Network.Lobby;
using Core.Network.Session;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Lobby.UI
{

    public class LobbyScreen : MonoBehaviour
    {
        [SerializeField] private Button leaveBtn;
        [SerializeField] private Button startButton;
        [SerializeField] private TMP_Text hintTxt;

        private ConnectionService connectionService;
        private NetworkManager networkManager;
        private SessionStateProvider sessionStateProvider;
        private ILobbyController lobbyController;

        [Inject]
        private void Construct(ConnectionService connectionService, NetworkManager networkManager,
                               ILobbyController lobbyController, SessionStateProvider sessionStateProvider)
        {
            this.connectionService = connectionService;
            this.networkManager = networkManager;
            this.lobbyController = lobbyController;
            this.sessionStateProvider = sessionStateProvider;
        }

        private void Awake()
        {
            leaveBtn.onClick.AddListener(OnDisconnectClicked);
            startButton.onClick.AddListener(OnStartClicked);
        }

        private void Start()
        {
            startButton.gameObject.SetActive(networkManager.IsHost);
            sessionStateProvider.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            sessionStateProvider.Changed -= Refresh;
        }

        private void OnDisconnectClicked()
        {
            connectionService.Disconnect();
        }

        private void OnStartClicked()
        {
            lobbyController.StartGame();
        }

        private void Refresh()
        {
            startButton.interactable = lobbyController.CanStartGame;
            hintTxt.text = GetHintText();
        }

        private string GetHintText()
        {
            if (!sessionStateProvider.IsActive)
                return "Synchronizing...";
            if (sessionStateProvider.Phase != ESessionPhase.Lobby)
                return "Starting...";
            if (networkManager.IsHost)
                return "Press Start, when everyone is here";
            else
                return "Waiting for the host...";
        }
    }

}