using UnityEngine;

namespace Core.Network.Config
{
    [CreateAssetMenu(fileName = "SessionConfig", menuName = "Scriptable Objects/SessionConfig")]
    public class SessionConfig : ScriptableObject
    {
        [SerializeField]
        private int maxPlayers;
        public int MaxPlayers => maxPlayers;
    }
}
