using Core.Items;
using Core.Network.Config;
using Core.Network.UTP;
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
        [SerializeField]
        private NetworkSimulatorSetup networkSimulatorPrefab;
        [SerializeField]
        private ItemConfig itemConfig;

        public NetworkManager NetworkManagerPrefab { get => networkManagerPrefab; }
        public SessionConfig SessionConfig { get => sessionConfig; }
        public LoadingScreen LoadingScreenPrefab { get => loadingScreenPrefab; }
        public InputActionAsset InputActions { get => inputActions; }
        public NetworkSimulatorSetup NetworkSimulatorPrefab { get => networkSimulatorPrefab; }
        public ItemConfig ItemConfig { get => itemConfig; }

    }

}