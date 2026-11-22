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
        [SerializeField] private Transform head;   // CameraEyes: the owner's real view

        private IPlayerInput input;
        private ItemAuthority authority;

        [Inject]
        private void Construct(IPlayerInput input, ItemAuthority authority)
        {
            this.input = input;
            this.authority = authority;
        }

        // ---------------- Owner side ----------------

        private void Update()
        {
            if (!IsSpawned || !IsOwner)
                return;

            if (input.SpawnItemPressed)
                RequestSpawnRpc(head.position, head.forward);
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
    }
}
