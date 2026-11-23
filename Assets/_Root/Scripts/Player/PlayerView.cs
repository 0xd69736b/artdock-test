using Core.Network.Config;
using Core.Network.Session;
using Core.Player.Input;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Player
{
    public class PlayerView : NetworkBehaviour
    {
        private static readonly int BASE_COLOR_ID = Shader.PropertyToID("_BaseColor");

        [SerializeField]
        private Renderer[] tinted;

        private SessionStateProvider sessionProvider;
        private SessionConfig sessionConfig;
        private IPlayerInput input;
        private MaterialPropertyBlock block;
        private int appliedColor = -1;

        [Inject]
        private void Construct(SessionStateProvider sessionProvider, SessionConfig sessionConfig, IPlayerInput input)
        {
            this.sessionProvider = sessionProvider;
            this.sessionConfig = sessionConfig;
            this.input = input;
        }

        public override void OnNetworkSpawn()
        {
            block = new MaterialPropertyBlock();
            sessionProvider.Changed += ApplyColor;
            ApplyColor();
        }

        public override void OnNetworkDespawn()
        {
            if (sessionProvider != null)
                sessionProvider.Changed -= ApplyColor;
        }

        private void Update()
        {
            if (IsSpawned && IsOwner && input.ChangeColorPressed && sessionProvider.IsActive)
                sessionProvider.State.RequestNextColor();
        }

        // Changed also fires on every ping update, so skip when the color is the same.
        private void ApplyColor()
        {
            if (!sessionProvider.TryGetPlayer(OwnerClientId, out SessionPlayer player) || player.ColorIndex == appliedColor)
                return;

            appliedColor = player.ColorIndex;
            block.SetColor(BASE_COLOR_ID, sessionConfig.GetPlayerColor(player.ColorIndex));
            foreach (Renderer target in tinted)
                target.SetPropertyBlock(block);
        }
    }
}