using Core.Network;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Menu.UI
{

    public class ConnectionScreen : MonoBehaviour
    {
        [SerializeField]
        private Button joinBtn;
        [SerializeField]
        private Button hostBtn;
        [SerializeField]
        private TMP_InputField addressTxt;
        [SerializeField]
        private TMP_Text statusTxt;

        private ConnectionService connectionService;

        [Inject]
        private void Construct(ConnectionService connectionService)
        {
            this.connectionService = connectionService;
        }


        private void Awake()
        {
            joinBtn.onClick.AddListener(OnJoinClicked);
            hostBtn.onClick.AddListener(OnHostClicked);
        }

        private void Start()
        {
            ((TMP_Text)addressTxt.placeholder).text = connectionService.AddressHint;
            connectionService.StateChanged += OnStateChanged;
            OnStateChanged(connectionService.State);
        }

        private void OnDestroy()
        {
            connectionService.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(EConnectionState state)
        {
            statusTxt.text = state switch
            {
                EConnectionState.Connecting => state.ToString(),
                EConnectionState.Connected => state.ToString(),
                _ => DisconnectReasonText.ToMessage(connectionService.LastDisconnectReason),
            };
        }

        private void OnJoinClicked()
        {
            if(!connectionService.Join(addressTxt.text, out string error))
                statusTxt.text = error;
        }

        private void OnHostClicked()
        {
            if(!connectionService.Host(addressTxt.text, out string error))
                statusTxt.text = error;
        }


    }

}