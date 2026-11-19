using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Network.Spawn
{
    public class NetworkPrefabInjector : IInitializable, IDisposable
    {
        private readonly NetworkManager networkManager;
        private readonly DiContainer container;
        private readonly List<GameObject> registered = new List<GameObject>();

        public NetworkPrefabInjector(NetworkManager networkManager, DiContainer container)
        {
            this.networkManager = networkManager;
            this.container = container;
        }

        public void Initialize()
        {
            foreach (NetworkPrefabsList list in networkManager.NetworkConfig.Prefabs.NetworkPrefabsLists)
                foreach (NetworkPrefab entry in list.PrefabList)
                {
                    if (entry.Prefab == null)
                        continue;

                    networkManager.PrefabHandler.AddHandler(entry.Prefab, new InjectorPrefabHandler(container, entry.Prefab));
                    registered.Add(entry.Prefab);
                }
        }

        public void Dispose()
        {
            if (networkManager == null)
                return;

            foreach (GameObject prefab in registered)
                networkManager.PrefabHandler.RemoveHandler(prefab);
        }
    }
}
