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
        }



        private void OnJoinClicked()
        {
            connectionService.Join(addressTxt.text);
        }

        private void OnHostClicked()
        {
            connectionService.Host(addressTxt.text);
        }


    }

}