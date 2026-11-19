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
        public int MaxPlayers => maxPlayers;
        public NetworkObject SessionStatePrefab => sessionStatePrefab;
        public int SceneLoadTimeout => sceneLoadTimeout;
    }
}
