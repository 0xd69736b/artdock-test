using Core.Network.Session;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lobby.UI
{

    public class PlayerRecordView : MonoBehaviour
    {
        [SerializeField] private TMP_Text playerName;
        [SerializeField] private TMP_Text pingLabel;
        [SerializeField] private Button kickButton;

        private ulong clientId;
        private Action<ulong> onKick;

        private void Awake()
        {
            kickButton.onClick.AddListener(OnKickClicked);
        }

        public void Bind(SessionPlayer player, bool canKick, Action<ulong> onKick)
        {
            clientId = player.ClientId;
            this.onKick = onKick;

            string text = player.Name;
            if (player.IsHost) 
                text += "  <color=#F5C26B>(host)</color>";
            if (player.IsLocal) 
                text += "  <color=#8FB8FF>(you)</color>";
            playerName.text = text;

            // The host has no RTT to itself; every client row shows its RTT to the host.
            pingLabel.text = player.IsHost ? string.Empty : FormatPing(player.PingMs);
            kickButton.gameObject.SetActive(canKick);
        }

        private string FormatPing(int pingMs)
        {
            string color = pingMs < 100 ? "#7CE38B" : pingMs < 250 ? "#F5C26B" : "#FF7A6E";
            return $"<color={color}>{pingMs} ms</color>";
        }

        private void OnKickClicked()
        {
            onKick?.Invoke(clientId);
        }
    }

}