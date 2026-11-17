using Core.Network.Config;
using Unity.Netcode;
using UnityEngine;

namespace Core.Infrastructure.Config
{

    [CreateAssetMenu(fileName = "ProjectDepsConfig", menuName = "Scriptable Objects/ProjectDepsConfig")]
    public class ProjectDepsConfig : ScriptableObject
    {
        [SerializeField]
        private NetworkManager networkManagerPrefab;
        [SerializeField]
        private SessionConfig sessionConfig;
        

        public NetworkManager NetworkManagerPrefab { get => networkManagerPrefab; }
        public SessionConfig SessionConfig { get => sessionConfig; }
    }

}