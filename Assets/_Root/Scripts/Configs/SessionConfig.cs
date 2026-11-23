using Unity.Netcode;
using UnityEngine;

namespace Core.Network.Config
{
    [CreateAssetMenu(fileName = "SessionConfig", menuName = "Scriptable Objects/SessionConfig")]
    public class SessionConfig : ScriptableObject
    {
        [SerializeField]
        private int maxPlayers;
        [SerializeField]
        private NetworkObject sessionStatePrefab;
        [SerializeField]
        private int sceneLoadTimeout = 30;
        [SerializeField]
        private Color[] playerColors =
            {
                new Color(0.36f, 0.62f, 0.95f), // blue
                new Color(0.95f, 0.42f, 0.38f), // red
                new Color(0.40f, 0.82f, 0.45f), // green
                new Color(0.98f, 0.80f, 0.30f), // yellow
                new Color(0.70f, 0.48f, 0.95f), // purple
                new Color(0.98f, 0.58f, 0.25f), // orange
                new Color(0.35f, 0.85f, 0.85f), // teal
                new Color(0.95f, 0.55f, 0.80f), // pink
            };
        [SerializeField]
        private float colorChangeCooldown = 0.5f;

        public int MaxPlayers => maxPlayers;
        public NetworkObject SessionStatePrefab => sessionStatePrefab;
        public int SceneLoadTimeout => sceneLoadTimeout;
        public int PlayerColorCount => playerColors.Length;
        public float ColorChangeCooldown => colorChangeCooldown;

        public Color GetPlayerColor(int index)
        {
            return playerColors.Length == 0 ? Color.white : playerColors[index % playerColors.Length];
        }
    }
}
