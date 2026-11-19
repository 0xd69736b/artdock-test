using Core.Network.Session;
using UnityEngine;
using Zenject;

namespace Loading.UI
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;

        private SessionStateProvider provider;

        [Inject]
        private void Construct(SessionStateProvider provider)
        {
            this.provider = provider;
            this.provider.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (provider != null)
                provider.Changed -= Refresh;
        }

        private void Refresh()
        {
            bool visible = provider.IsActive && provider.Phase == ESessionPhase.Loading;
            if (root.activeSelf == visible)
                return;

            root.SetActive(visible);
            Debug.Log($"[Loading] Screen {(visible ? "shown" : "hidden")}");
        }
    }
}