using Core.Player.Input;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Items
{
    /// <summary>
    /// Item interaction for one avatar: the owner turns input into requests,
    /// the host receives them and forwards them to <see cref="ItemAuthority"/>.
    /// </summary>
    public class PlayerItemHands : NetworkBehaviour
    {
        [SerializeField] private Transform head;
        [SerializeField] private Transform holdRoot;
        [SerializeField] private CharacterController characterController;

        private IPlayerInput input;
        private ItemAuthority authority;
        private ItemRegistry registry;
        private ItemConfig config;

        // time delay before set it as picked
        private float grabPendingUntil = -1f;
        //Object in process of releasing from hands
        private NetworkPhysicalItem releasing;
        //time delay before set it as released
        private float releasePendingUntil = -1f;

        [Inject]
        private void Construct(IPlayerInput input, ItemAuthority authority, ItemRegistry registry, ItemConfig config)
        {
            this.input = input;
            this.authority = authority;
            this.registry = registry;
            this.config = config;
        }

        // ---------------- Owner side ----------------

        private void Update()
        {
            if (!IsSpawned || !IsOwner)
                return;

            bool isHolding = registry.FindHeldBy(OwnerClientId, out NetworkPhysicalItem held);
            float now = Time.time;

            //mark it grabbed
            if (isHolding)
                grabPendingUntil = -1f;

            // release confirmed
            if (releasing != null && (held != releasing || now > releasePendingUntil))
                releasing = null;

            if (input.SpawnItemPressed)
                RequestSpawnRpc(head.position, head.forward);

            if (!isHolding)
            {
                if (now < grabPendingUntil || !input.InteractPressed)
                    return;

                bool success = FindGrabTarget(out NetworkPhysicalItem target);
                if (!success)
                    return;

                grabPendingUntil = now + config.RequestTimeout;

                RequestGrabRpc(target.NetworkObject);

                return;
            }

            // holder уже я, но владение может быть ещё в пути, или ждём ответа на отпускание
            if (!held.IsOwner || releasing != null)
                return;

            if (input.ThrowPressed)
                Release(held, head.forward * config.ThrowSpeed + characterController.velocity);
            else if (input.InteractPressed)
                Release(held, characterController.velocity);
            else if (input.DeletePressed)
                RequestDeleteRpc(held.NetworkObject);
        }

        private void LateUpdate()
        {
            if (!IsSpawned || !IsOwner)
                return;

            bool isHolding = registry.FindHeldBy(OwnerClientId, out NetworkPhysicalItem held);
            if (isHolding && held.IsOwner && held != releasing)
                held.transform.SetPositionAndRotation(holdRoot.position, holdRoot.rotation);
        }


        private void Release(NetworkPhysicalItem item, Vector3 velocity)
        {
            releasing = item;
            releasePendingUntil = Time.time + config.RequestTimeout;
            RequestReleaseRpc(item.NetworkObject, item.transform.position, item.transform.rotation, velocity);
        }

        private bool FindGrabTarget(out NetworkPhysicalItem item)
        {
            if (!Physics.Raycast(head.position, head.forward, out RaycastHit hit, config.GrabRange,
                 Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                item = null;
                return false;
            }

            item = hit.collider.GetComponentInParent<NetworkPhysicalItem>();

            if(item == null)
                return false;

            if (item.IsHeld)
                return false;

            return true;
        }

       


        // ---------------- Host side ----------------

        [Rpc(SendTo.Server)]
        private void RequestSpawnRpc(Vector3 headPosition, Vector3 forward, RpcParams rpcParams = default)
        {
            if (!IsFromOwner(rpcParams))
                return;

            if (!authority.TrySpawn(OwnerClientId, head, headPosition, forward, out string reason))
                Debug.Log($"[Items] Rejected spawn from client {OwnerClientId}: {reason}");
        }

        // Requests are accepted only for the avatar the sender owns.
        private bool IsFromOwner(RpcParams rpcParams)
        {
            return rpcParams.Receive.SenderClientId == OwnerClientId;
        }

        [Rpc(SendTo.Server)]
        private void RequestGrabRpc(NetworkObjectReference itemRef, RpcParams rpcParams = default)
        {
            if (!IsFromOwner(rpcParams))
                return;
            if (!authority.TryGrab(OwnerClientId, head.position, Resolve(itemRef), out string reason))
            {
                Debug.Log($"[Items] Rejected grab from client {OwnerClientId}: {reason}");
                GrabRejectedRpc();
            }
        }

        [Rpc(SendTo.Server)]
        private void RequestReleaseRpc(NetworkObjectReference itemRef, Vector3 position, Quaternion rotation,
                                       Vector3 velocity, RpcParams rpcParams = default)
        {
            if (!IsFromOwner(rpcParams))
                return;
            if (!authority.TryRelease(OwnerClientId, head.position, Resolve(itemRef), position, rotation, velocity, out string reason))
            {
                Debug.Log($"[Items] Rejected release from client {OwnerClientId}: {reason}");
                ReleaseRejectedRpc();
            }
        }

        [Rpc(SendTo.Server)]
        private void RequestDeleteRpc(NetworkObjectReference itemRef, RpcParams rpcParams = default)
        {
            if (!IsFromOwner(rpcParams))
                return;
            if (!authority.TryDelete(OwnerClientId, Resolve(itemRef), out string reason))
                Debug.Log($"[Items] Rejected delete from client {OwnerClientId}: {reason}");
        }

        [Rpc(SendTo.Owner)]
        private void GrabRejectedRpc()
        {
            grabPendingUntil = -1f;
        }

        [Rpc(SendTo.Owner)]
        private void ReleaseRejectedRpc()
        {
            releasing = null;
        }

        private NetworkPhysicalItem Resolve(NetworkObjectReference reference)
        {
            return reference.TryGet(out NetworkObject obj) ? obj.GetComponent<NetworkPhysicalItem>() : null;
        }
    }
}
