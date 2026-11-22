using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Items
{
    public class ItemAuthority
    {
        private readonly NetworkManager networkManager;
        private readonly ItemRegistry registry;
        private readonly ItemConfig config;
        private readonly Dictionary<ulong, float> nextSpawnTime = new Dictionary<ulong, float>();

        public ItemAuthority(NetworkManager networkManager, ItemRegistry registry, ItemConfig config)
        {
            this.networkManager = networkManager;
            this.registry = registry;
            this.config = config;
        }

        /// <summary>
        /// Spawns a host-owned item in front of the player. The client's own head is used when plausible:
        /// the host's copy lags behind, so the item would appear where the player was a moment ago.
        /// </summary>
        public bool TrySpawn(ulong clientId, Transform hostHead, Vector3 claimedHeadPosition, Vector3 claimedForward,
                             out string reason)
        {
            float now = Time.time;
            if (nextSpawnTime.TryGetValue(clientId, out float allowedAt) && now < allowedAt)
                return Fail("spawn cooldown", out reason);
            if (registry.Count >= config.MaxItems)
                return Fail($"item limit {config.MaxItems} reached", out reason);

            nextSpawnTime[clientId] = now + config.SpawnCooldown;

            bool plausible = Vector3.Distance(claimedHeadPosition, hostHead.position) <= config.LagTolerance;
            Vector3 origin = plausible ? claimedHeadPosition : hostHead.position;
            Vector3 forward = Vector3.ProjectOnPlane(plausible ? claimedForward : hostHead.forward, Vector3.up);
            forward = forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.forward;

            Vector3 position = origin + forward * config.SpawnDistance;
            Quaternion rotation = Quaternion.LookRotation(forward);

            NetworkObject item = networkManager.SpawnManager.InstantiateAndSpawn(config.ItemPrefab,
                NetworkManager.ServerClientId, destroyWithScene: true, position: position, rotation: rotation);

            Debug.Log($"[Items] Client {clientId} spawned item {item.NetworkObjectId} ({registry.Count} total)");
            reason = null;
            return true;
        }

        private static bool Fail(string message, out string reason)
        {
            reason = message;
            return false;
        }
    }
}
