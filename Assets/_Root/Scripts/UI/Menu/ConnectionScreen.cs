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
        private TMP_InputField portTxt;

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



        private void OnJoinClicked()
        {
            string address = string.Empty;
            if(!EndpointValidator.TryParsePort(portTxt.text, out ushort port, out string error) || 
               !EndpointValidator.TryParseJoinAddress(addressTxt.text, out address, out error))
            {
                Debug.LogWarning(error);
                return;
            }

            connectionService.Join(address, port);
        }

        private void OnHostClicked()
        {
            if (!EndpointValidator.TryParsePort(portTxt.text, out ushort port, out string error))
            {
                Debug.LogWarning(error);
                return;
            }
            connectionService.Host(port);
        }


    }

}