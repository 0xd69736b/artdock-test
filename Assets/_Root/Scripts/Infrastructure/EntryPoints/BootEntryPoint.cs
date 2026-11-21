using Core;
using Core.Infrastructure;
using UnityEngine;
using Zenject;

namespace Boot.EntryPoint
{

    public class BootEntryPoint : MonoBehaviour
    {
        private SceneLoaderService _sceneLoaderService;

        [Inject]
        private void Construct(SceneLoaderService sceneLoaderService)
        {
            _sceneLoaderService = sceneLoaderService;
        }

        private void Start()
        {
            DoSetup();
        }

        private void DoSetup()
        {
            Application.targetFrameRate = 60;
            _sceneLoaderService.LoadScene(SceneConstants.MENU_SCENE_NAME, null);
        }
    }

}