using Core.Infrastructure.Config;
using Core.Infrastructure.Launch;
using Core.Network;
using Core.Network.UTP;
using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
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

            InstallTransport();
        }

        private void InstallTransport()
        {
            Container.Bind<UnityTransport>().FromMethod(FindUnityTransport).AsSingle();
            Container.Bind<ITransportAdapter>().To<UnityTransportAdapter>().AsSingle();
        }

        private UnityTransport FindUnityTransport(InjectContext context)
        {
            NetworkManager networkManager = context.Container.Resolve<NetworkManager>();
            UnityTransport transport = networkManager.GetComponentInChildren<UnityTransport>();

            if (transport == null)
                throw new InvalidOperationException("UnityTransport not found under the NetworkManager prefab.");

            return transport;
        }


    }

}