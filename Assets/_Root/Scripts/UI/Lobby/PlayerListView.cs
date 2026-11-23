using Core.Network.Session;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Lobby.UI
{

    public class PlayerListView : MonoBehaviour
    {
        [SerializeField]
        private PlayerRecordView recordTemplate;
        [SerializeField]
        private Transform recParent;

        private readonly List<PlayerRecordView> records = new List<PlayerRecordView>();
        private SessionStateProvider provider;
        private ISessionModeration moderation;

        [Inject]
        private void Construct(SessionStateProvider provider, ISessionModeration moderation)
        {
            this.provider = provider;
            this.moderation = moderation;
        }

        private void Start()
        {
            provider.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (provider != null)
                provider.Changed -= Refresh;
        }

        private void Refresh()
        {
            IReadOnlyList<SessionPlayer> players = provider.Players;
            while (records.Count < players.Count)
                records.Add(Instantiate(recordTemplate, recParent));

            for (int i = 0; i < records.Count; i++)
            {
                bool used = i < players.Count;
                records[i].gameObject.SetActive(used);
                if (used)
                    records[i].Bind(players[i], moderation.CanKick(players[i].ClientId), moderation.Kick);
            }
        }
    }
}