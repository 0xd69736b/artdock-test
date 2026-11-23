using Core.Infrastructure.Config;
using Core.Infrastructure.Launch;
using Core.Items;
using Core.Network;
using Core.Network.Approve;
using Core.Network.Approve.Payload;
using Core.Network.Approve.Rules;
using Core.Network.Levels;
using Core.Network.Session;
using Core.Network.Spawn;
using Core.Network.UTP;
using Core.Player.Input;
using Loading.UI;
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
            Container.BindInterfacesTo<PlayerInputSystem>().AsSingle().WithArguments(projectDeps.InputActions);

            Container.BindInstance(LaunchOptions.FromCommandLine());
            Container.Bind<LaunchAutoStarter>().AsSingle();

            Container.BindInterfacesAndSelfTo<SessionSceneFlow>().AsSingle();
            Container.BindInterfacesTo<NetworkPrefabInjector>().AsSingle();
            Container.Bind<SessionStateProvider>().AsSingle().NonLazy();

            InstallTransport();
            InstallConnection();

            Container.Bind<LoadingScreen>().FromComponentInNewPrefab(projectDeps.LoadingScreenPrefab).AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<LevelLoadCoordinator>().AsSingle();
            Container.BindInterfacesTo<SessionHost>().AsSingle();
            Container.BindInterfacesTo<PingReporter>().AsSingle();
            InstallItems();
        }

        private void InstallTransport()
        {
            Container.Bind<UnityTransport>().FromMethod(FindUnityTransport).AsSingle();
            Container.Bind<ITransportAdapter>().To<UnityTransportAdapter>().AsSingle();
            Container.Bind<NetworkSimulatorSetup>().FromComponentInNewPrefab(projectDeps.NetworkSimulatorPrefab).AsSingle().NonLazy();
        }

        private UnityTransport FindUnityTransport(InjectContext context)
        {
            NetworkManager networkManager = context.Container.Resolve<NetworkManager>();
            UnityTransport transport = networkManager.GetComponentInChildren<UnityTransport>();

            if (transport == null)
                throw new InvalidOperationException("UnityTransport not found under the NetworkManager prefab.");

            return transport;
        }

        private void InstallConnection()
        {
            Container.BindInstance(projectDeps.SessionConfig);
            Container.Bind<BuildInfo>().AsSingle();
            Container.Bind<PlayerRegistry>().AsSingle();
            Container.Bind<LocalPlayerProfile>().AsSingle();
            Container.Bind<IConnectionPayloadProvider>().To<PlayerPayloadProvider>().AsSingle();

            // Approve rules run in binding order. Order matters.

            Container.Bind<IApproveRule>().To<BuildVersionRule>().AsSingle();
            Container.Bind<IApproveRule>().To<PlayerNameRule>().AsSingle();
            Container.Bind<IApproveRule>().To<SessionPhaseRule>().AsSingle();
            Container.Bind<IApproveRule>().To<MaxPlayersRule>().AsSingle();
            Container.Bind<IApproveRule>().To<DuplicatePlayerRule>().AsSingle();

            Container.BindInterfacesAndSelfTo<ConnectionApprovalHandler>().AsSingle();
        }


        private void InstallItems()
        {
            Container.BindInstance(projectDeps.ItemConfig);
            Container.Bind<ItemRegistry>().AsSingle();
            Container.BindInterfacesAndSelfTo<ItemAuthority>().AsSingle();
        }


    }

}