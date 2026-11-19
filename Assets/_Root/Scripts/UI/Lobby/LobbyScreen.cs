using Core.Network;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Lobby.UI
{

    public class LobbyScreen : MonoBehaviour
    {
        [SerializeField] private Button leaveBtn;

        private ConnectionService connectionService;

        [Inject]
        private void Construct(ConnectionService connectionService)
        {
            this.connectionService = connectionService;
        }

        private void Awake()
        {
            leaveBtn.onClick.AddListener(OnDisconnectClicked);
        }

        private void OnDisconnectClicked()
        {
            connectionService.Disconnect();
        }
    }

}