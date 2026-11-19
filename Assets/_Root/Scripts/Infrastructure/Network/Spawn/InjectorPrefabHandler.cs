using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Core.Network.Spawn
{
    public class InjectorPrefabHandler : INetworkPrefabInstanceHandler
    {
        private readonly DiContainer container;
        private readonly GameObject prefab;

        public InjectorPrefabHandler(DiContainer container, GameObject prefab)
        {
            this.container = container;
            this.prefab = prefab;
        }

        public NetworkObject Instantiate(ulong ownerClientId, Vector3 position, Quaternion rotation)
        {
            NetworkObject netInstance = container.InstantiatePrefabForComponent<NetworkObject>(prefab, position, rotation, null);

            netInstance.transform.SetParent(null, true);
            SceneManager.MoveGameObjectToScene(netInstance.gameObject, SceneManager.GetActiveScene());

            return netInstance;
        }

        public void Destroy(NetworkObject networkObject)
        {
            Object.Destroy(networkObject.gameObject);
        }
    }


}
