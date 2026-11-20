using Unity.Netcode;
using Zenject;
using UnityEngine;
using TMPro;
using Core.Network.Session;

namespace Core.Player.UI
{
    public class PlayerNamePlate : NetworkBehaviour
    {
        [SerializeField]
        private TMP_Text nameLabel;

        private SessionStateProvider sessionProvider;

        [Inject]
        private void Construct(SessionStateProvider sessionProvider)
        {
            this.sessionProvider = sessionProvider;
        }

        public override void OnNetworkSpawn()
        {
            if (IsOwner)
            {
                nameLabel.gameObject.SetActive(false);
                return;
            }

            sessionProvider.Changed += Refresh;
            Refresh();
        }

        public override void OnNetworkDespawn()
        {
            if (sessionProvider != null)
                sessionProvider.Changed -= Refresh;
        }

        private void LateUpdate()
        {
            Camera viewer = Camera.main;
            if (viewer != null && nameLabel.gameObject.activeSelf)
                nameLabel.transform.rotation = viewer.transform.rotation;
        }

        private void Refresh()
        {
            if (sessionProvider.TryGetPlayer(OwnerClientId, out SessionPlayer player))
                nameLabel.text = player.Name;
        }
    }
}
