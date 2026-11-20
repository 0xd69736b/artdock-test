using Core.Network.Config;
using Loading.UI;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.Infrastructure.Config
{

    [CreateAssetMenu(fileName = "ProjectDepsConfig", menuName = "Scriptable Objects/ProjectDepsConfig")]
    public class ProjectDepsConfig : ScriptableObject
    {
        [SerializeField]
        private NetworkManager networkManagerPrefab;
        [SerializeField]
        private SessionConfig sessionConfig;
        [SerializeField]
        private LoadingScreen loadingScreenPrefab;
        [SerializeField]
        private InputActionAsset inputActions;        

        public NetworkManager NetworkManagerPrefab { get => networkManagerPrefab; }
        public SessionConfig SessionConfig { get => sessionConfig; }
        public LoadingScreen LoadingScreenPrefab { get => loadingScreenPrefab; }
        public InputActionAsset InputActions { get => inputActions; }
    }

}