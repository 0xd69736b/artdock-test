using Core.Infrastructure.Launch;
using Unity.Multiplayer.Tools.NetworkSimulator.Runtime;
using UnityEngine;
using Zenject;

namespace Core.Network.UTP
{
    /// <summary>
    /// Test-only: -netDelay / -netJitter / -netLoss add Multiplayer Tools' Network Simulator,
    /// which delays and drops this instance's Unity Transport packets.
    /// </summary>
    public class NetworkSimulatorSetup : MonoBehaviour
    {
        [SerializeField] private NetworkSimulator simulator;

        [Inject]
        private void Construct(LaunchOptions options)
        {
            if (!options.HasNetSimulation)
            {
                Destroy(gameObject);
                return;
            }

            simulator.ConnectionPreset = NetworkSimulatorPreset.Create("Launch args",
                packetDelayMs: options.NetDelayMs,
                packetJitterMs: options.NetJitterMs,
                packetLossPercent: options.NetLossPercent);

            Debug.Log($"[Transport] Simulating delay {options.NetDelayMs} ms, jitter {options.NetJitterMs} ms, loss {options.NetLossPercent}%");
        }

        private void OnValidate()
        {
            if (simulator == null)
                simulator = GetComponent<NetworkSimulator>();
        }
    }

}