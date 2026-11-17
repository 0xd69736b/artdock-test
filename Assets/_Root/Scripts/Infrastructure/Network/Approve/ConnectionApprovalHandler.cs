using Core.Network.Approve.Rules;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Zenject;

namespace Core.Network.Approve
{

    public class ConnectionApprovalHandler : IInitializable, IDisposable
    {
        private NetworkManager networkManager;
        private List<IApproveRule> rules;
        private PlayerRegistry registry;

        public ConnectionApprovalHandler(NetworkManager networkManager, List<IApproveRule> rules, PlayerRegistry registry)
        {
            this.networkManager = networkManager;
            this.rules = rules;
            this.registry = registry;
        }

        public void Initialize()
        {
            networkManager.ConnectionApprovalCallback = Handle;
            networkManager.OnClientDisconnectCallback += OnClientDisconnect;
            networkManager.OnServerStopped += OnServerStopped;
        }

        public void Dispose()
        {
            networkManager.ConnectionApprovalCallback = null;
            networkManager.OnClientDisconnectCallback -= OnClientDisconnect;
            networkManager.OnServerStopped -= OnServerStopped;
        }

        private void OnClientDisconnect(ulong clientId)
        {
            if(networkManager.IsServer)
                registry.Remove(clientId);
        }

        private void OnServerStopped(bool isHost)
        {
                registry.Clear();
        }

        private void Handle(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            var context = new ApproveContext(request.ClientNetworkId, request.Payload);
            response.CreatePlayerObject = false;
            response.Pending = false;

            foreach (IApproveRule rule in rules)
            {
                if (!rule.Check(context, out string reason))
                {
                    response.Approved = false;
                    response.Reason = reason;
                    Debug.Log($"[Approval] Rejected {context.ClientId}: {reason}");
                    return;
                }
            }

            response.Approved = true;
            registry.Add(new ConnectedPlayer(context.ClientId));
            Debug.Log($"[Approval] Approved {context.ClientId} ({registry.Count})");
        }
    }

}