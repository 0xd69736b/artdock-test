using Core.Network.Session;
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
        public int MaxPlayers => maxPlayers;
        public NetworkObject SessionStatePrefab => sessionStatePrefab;
    }
}
