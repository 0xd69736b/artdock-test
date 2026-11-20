using Core.Network.Spawn;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Infrastructure
{

    public class GameInstaller : MonoInstaller
    {
        [SerializeField]
        private NetworkObject playerPrefab;
        [SerializeField]
        private Transform[] spawnPoints;

        public override void InstallBindings()
        {
            Container.BindInterfacesTo<PlayerSpawner>().AsSingle().WithArguments(playerPrefab, spawnPoints);
        }
    }

}