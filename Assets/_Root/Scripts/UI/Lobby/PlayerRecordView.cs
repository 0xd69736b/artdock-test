using Core.Network.Session;
using TMPro;
using UnityEngine;

namespace Lobby.UI
{

    public class PlayerRecordView : MonoBehaviour
    {
        [SerializeField] 
        private TMP_Text playerName;

        public void Bind(SessionPlayer player)
        {
            string text = player.Name;
            if (player.IsHost) text += "  <color=#F5C26B>(host)</color>";
            if (player.IsLocal) text += "  <color=#8FB8FF>(you)</color>";
            playerName.text = text;
        }
    }

}