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
            NetworkObject netInstance = GameObject.Instantiate(prefab, position, rotation, null).GetComponent<NetworkObject>();
            container.InjectGameObject(netInstance.gameObject);
            return netInstance;
        }

        public void Destroy(NetworkObject networkObject)
        {
            Object.Destroy(networkObject.gameObject);
        }
    }


}
