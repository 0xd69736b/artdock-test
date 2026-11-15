using Core.Infrastructure.Launch;
using UnityEngine;
using Zenject;

namespace Menu.EntryPoint
{

    public class MenuEntryPoint : MonoBehaviour
    {

        private LaunchAutoStarter autoStarter;


        [Inject]
        private void Construct(LaunchAutoStarter autoStarter)
        {
            this.autoStarter = autoStarter;
        }


        private void Start()
        {
            autoStarter.TryAutoStart();
        }
    }

}