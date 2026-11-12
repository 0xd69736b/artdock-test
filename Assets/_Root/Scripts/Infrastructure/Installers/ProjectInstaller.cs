using Zenject;

namespace Core.Infrastructure
{

    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SceneLoaderService>().AsSingle();
        }
    }

}