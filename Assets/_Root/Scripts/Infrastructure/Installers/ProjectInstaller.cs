using Core.Infrastructure.Config;
using Core.Infrastructure.Launch;
using Core.Network;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Infrastructure
{

    public class ProjectInstaller : MonoInstaller
    {
        [SerializeField]
        private ProjectDepsConfig projectDeps;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SceneLoaderService>().AsSingle();
            Container.Bind<NetworkManager>().FromMethod(_ => Instantiate(projectDeps.NetworkManagerPrefab)).AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<ConnectionService>().AsSingle().NonLazy();

            Container.BindInstance(LaunchOptions.FromCommandLine());
            Container.Bind<LaunchAutoStarter>().AsSingle();
        }

    }

}