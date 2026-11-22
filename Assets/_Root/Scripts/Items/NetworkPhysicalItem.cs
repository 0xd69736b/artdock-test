using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using Zenject;

namespace Core.Items
{
    [RequireComponent(typeof(NetworkObject), typeof(Rigidbody), typeof(NetworkTransform))]
    public class NetworkPhysicalItem : NetworkBehaviour
    {
        public const ulong NO_HOLDER = ulong.MaxValue;

        [SerializeField] private Rigidbody body;
        [SerializeField] private Collider itemCollider;
        [SerializeField] private float despawnBelowHeight = -10f;

        private readonly NetworkVariable<ulong> holder = new NetworkVariable<ulong>(NO_HOLDER);
        private ItemRegistry registry;

        public ulong HolderClientId => holder.Value;
        public bool IsHeld => holder.Value != NO_HOLDER;

        [Inject]
        private void Construct(ItemRegistry registry)
        {
            this.registry = registry;
        }

        private void FixedUpdate()
        {
            if (IsSpawned && IsServer && !IsHeld && transform.position.y < despawnBelowHeight)
            {
                Debug.Log($"[Items] Item {NetworkObjectId} fell out of the level; despawned");
                NetworkObject.Despawn();
            }
        }

        public override void OnNetworkSpawn()
        {
            holder.OnValueChanged += OnHolderChanged;
            registry.Add(this);
            ApplyPhysicsState();
        }

        public override void OnNetworkDespawn()
        {
            holder.OnValueChanged -= OnHolderChanged;
            registry.Remove(this);
        }

        private void OnHolderChanged(ulong previous, ulong current)
        {
            ApplyPhysicsState();
        }

        // Only the host simulates a free item; everyone else follows its NetworkTransform.
        private void ApplyPhysicsState()
        {
            bool simulate = IsServer && !IsHeld;
            body.isKinematic = !simulate;
            body.interpolation = simulate ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
            itemCollider.enabled = !IsHeld;
        }

        public void ServerAssignHolder(ulong clientId)
        {
            holder.Value = clientId;
            if (OwnerClientId != clientId)
                NetworkObject.ChangeOwnership(clientId);
            ApplyPhysicsState();
        }

        public void ServerRelease(Vector3 position, Quaternion rotation, Vector3 velocity)
        {
            holder.Value = NO_HOLDER;
            if (OwnerClientId != NetworkManager.ServerClientId)
                NetworkObject.RemoveOwnership();

            // Set transformations to holder's
            transform.SetPositionAndRotation(position, rotation);
            ApplyPhysicsState();
            body.position = position;
            body.rotation = rotation;
            body.linearVelocity = velocity;
            body.angularVelocity = Vector3.zero;
            body.WakeUp();
        }

        private void OnValidate()
        {
            if (body == null) 
                body = GetComponent<Rigidbody>();

            if (itemCollider == null) 
                itemCollider = GetComponent<Collider>();
        }
    }
}
