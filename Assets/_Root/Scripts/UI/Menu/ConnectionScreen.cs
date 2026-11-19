using Core.Network;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using static UnityEngine.LowLevelPhysics2D.PhysicsLayers;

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
        [SerializeField]
        private TMP_InputField playerNameTxt;

        private ConnectionService connectionService;
        private LocalPlayerProfile profile;

        [Inject]
        private void Construct(ConnectionService connectionService, LocalPlayerProfile profile)
        {
            this.connectionService = connectionService;
            this.profile = profile;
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
            playerNameTxt.text = profile.Name;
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
            if (!TryApplyPlayerName(out string error))
            {
                statusTxt.text = error;
                return;
            }

            if(!connectionService.Join(addressTxt.text, out error))
                statusTxt.text = error;
        }

        private void OnHostClicked()
        {
            if (!TryApplyPlayerName(out string error))
            {
                statusTxt.text = error;
                return;
            }

            if (!connectionService.Host(addressTxt.text, out error))
                statusTxt.text = error;
        }

        private bool TryApplyPlayerName(out string error)
        {
            bool success = PlayerNameValidator.TryNormalize(playerNameTxt.text, out string playerName, out error);
            if(success)
                profile.Name = playerName;
            return success;
        }


    }

}