using Core.Network;
using System.Net;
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
            if (!ushort.TryParse(portTxt.text, out ushort port))
            {
                Debug.Log($"issue with port value: {portTxt.text}");
                return;
            }
            if(!IPAddress.TryParse(addressTxt.text, out IPAddress addressInst))
            {
                Debug.Log($"issue with address value: {addressTxt.text}");
                return;
            }

            connectionService.Join(addressInst.ToString(), port);
        }

        private void OnHostClicked()
        {
            if(!ushort.TryParse(portTxt.text, out ushort port))
            {
                Debug.Log($"issue with port value: {portTxt.text}");
                return;
            }
            connectionService.Host(port);
        }


    }

}