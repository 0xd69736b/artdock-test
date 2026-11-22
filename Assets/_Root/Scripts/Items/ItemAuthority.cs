using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Items
{
    public class ItemAuthority : IInitializable, IDisposable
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

        public bool TryGrab(ulong clientId, Vector3 headPosition, NetworkPhysicalItem item, out string reason)
        {
            if (item == null || !item.IsSpawned)
                return Fail("item no longer exists", out reason);
            if (item.IsHeld)
                return Fail($"item {item.NetworkObjectId} is already held by client {item.HolderClientId}", out reason);
            if (registry.FindHeldBy(clientId, out NetworkPhysicalItem holdItem))
                return Fail("hands are busy", out reason);

            float distance = Vector3.Distance(item.transform.position, headPosition);
            if (distance > config.GrabRange + config.LagTolerance)
                return Fail($"item {item.NetworkObjectId} is too far ({distance:F1} m)", out reason);

            item.ServerAssignHolder(clientId);
            Debug.Log($"[Items] Client {clientId} grabbed item {item.NetworkObjectId}");
            reason = null;
            return true;
        }

        public bool TryRelease(ulong clientId, Vector3 headPosition, NetworkPhysicalItem item,
                               Vector3 position, Quaternion rotation, Vector3 velocity, out string reason)
        {
            if (item == null || !item.IsSpawned || item.HolderClientId != clientId)
                return Fail("not holding this item", out reason);

            //Check, that we really hold the cube
            if (Vector3.Distance(position, headPosition) > config.HoldDistance + config.LagTolerance)
            {
                position = item.transform.position;
                rotation = item.transform.rotation;
            }

            velocity = Vector3.ClampMagnitude(velocity, config.MaxThrowSpeed);

            item.ServerRelease(position, rotation, velocity);
            Debug.Log($"[Items] Client {clientId} released item {item.NetworkObjectId} at {velocity.magnitude:F1} m/s");
            reason = null;
            return true;
        }

        public bool TryDelete(ulong clientId, NetworkPhysicalItem item, out string reason)
        {
            if (item == null || !item.IsSpawned || item.HolderClientId != clientId)
                return Fail("not holding this item", out reason);

            Debug.Log($"[Items] Client {clientId} deleted item {item.NetworkObjectId}");
            item.NetworkObject.Despawn();
            reason = null;
            return true;
        }

        public void Initialize()
        {
            networkManager.OnClientDisconnectCallback += OnClientDisconnectCallback;
        }

        public void Dispose()
        {
            if(networkManager != null) 
                networkManager.OnClientDisconnectCallback -= OnClientDisconnectCallback;            
        }

        private void OnClientDisconnectCallback(ulong clientId)
        {
            nextSpawnTime.Remove(clientId);

            if (!networkManager.IsServer)
                return;

            if (!registry.FindHeldBy(clientId, out NetworkPhysicalItem item))
                return;

            item.ServerRelease(item.transform.position, item.transform.rotation, Vector3.zero);
            Debug.Log($"[Items] Client {clientId} disconnected while holding item {item.NetworkObjectId}; dropped");
        }
    }
}
