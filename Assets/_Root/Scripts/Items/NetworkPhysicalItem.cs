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

        private readonly NetworkVariable<ulong> holder = new NetworkVariable<ulong>(NO_HOLDER);
        private ItemRegistry registry;

        public ulong HolderClientId => holder.Value;
        public bool IsHeld => holder.Value != NO_HOLDER;

        [Inject]
        private void Construct(ItemRegistry registry)
        {
            this.registry = registry;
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

        private void OnValidate()
        {
            if (body == null) 
                body = GetComponent<Rigidbody>();

            if (itemCollider == null) 
                itemCollider = GetComponent<Collider>();
        }
    }
}
