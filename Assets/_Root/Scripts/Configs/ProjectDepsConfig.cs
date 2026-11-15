using Unity.Netcode;
using UnityEngine;

namespace Core.Infrastructure.Config
{

    [CreateAssetMenu(fileName = "ProjectDepsConfig", menuName = "Scriptable Objects/ProjectDepsConfig")]
    public class ProjectDepsConfig : ScriptableObject
    {
        [SerializeField]
        private NetworkManager networkManagerPrefab;

        public NetworkManager NetworkManagerPrefab { get => networkManagerPrefab; }

    }

}