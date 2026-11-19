using Core.Infrastructure.Launch;
using System.Threading;
using UnityEngine;
using Zenject;

namespace Game.EntryPoint
{

    public class GameEntryPoint : MonoBehaviour
    {
        [Inject]
        private void Construct(LaunchOptions options)
        {
            if (options.LoadDelaySeconds <= 0)
                return;

            Debug.Log($"[Loading] Simulating slow load: {options.LoadDelaySeconds} s");
            Thread.Sleep(options.LoadDelaySeconds * 1000);
        }

        private void Start()
        {
            Debug.Log("[Scenes] Game loaded");
        }
    }

}
