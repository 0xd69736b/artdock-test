using Core.Network;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zenject;

namespace Game.UI
{
    public class GameHud : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeBtn;
        [SerializeField] private Button leaveBtn;

        private ConnectionService connectionService;

        [Inject]
        private void Construct(ConnectionService connectionService)
        {
            this.connectionService = connectionService;
        }

        private void Awake()
        {
            resumeBtn.onClick.AddListener(OnResumeBtnClicked);
            leaveBtn.onClick.AddListener(OnLeaveBtnClicked);
        }

        private void Start()
        {
            SetPaused(false);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                SetPaused(!pausePanel.activeSelf);
        }

        private void SetPaused(bool paused)
        {
            pausePanel.SetActive(paused);
        }

        private void OnResumeBtnClicked()
        {
            SetPaused(false);
        }

        private void OnLeaveBtnClicked()
        {
            connectionService.Disconnect();
        }
    }
}