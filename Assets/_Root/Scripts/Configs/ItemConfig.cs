using Unity.Netcode;
using UnityEngine;

namespace Core.Items
{

    [CreateAssetMenu(fileName = "ItemConfig", menuName = "Scriptable Objects/ItemConfig")]
    public class ItemConfig : ScriptableObject
    {
        [SerializeField] private NetworkObject itemPrefab;

        [Header("Spawning")]
        [SerializeField, Min(1)] private int maxItems = 40;
        [SerializeField, Min(0f)] private float spawnCooldown = 0.4f;
        [SerializeField, Min(0.5f)] private float spawnDistance = 1.5f;

        [Tooltip("How far the head a client reports may be from the host's copy of that player. " +
                 "The host's copy lags behind by the interpolation buffer and jitter (~0.2-0.3 s) x sprint speed.")]
        [SerializeField, Min(0f)] private float lagTolerance = 4f;

        public NetworkObject ItemPrefab => itemPrefab;
        public int MaxItems => maxItems;
        public float SpawnCooldown => spawnCooldown;
        public float SpawnDistance => spawnDistance;
        public float LagTolerance => lagTolerance;

    }

}