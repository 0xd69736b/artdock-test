using Core.Network;
using Core.Player.Input;
using UnityEngine;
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
        private IPlayerInput playerInput;

        [Inject]
        private void Construct(ConnectionService connectionService, IPlayerInput playerInput)
        {
            this.connectionService = connectionService;
            this.playerInput = playerInput;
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

        private void OnDestroy()
        {
            playerInput.GameplayEnabled = false;
        }

        private void Update()
        {
            if (playerInput.PausePressed)
                SetPaused(!pausePanel.activeSelf);
        }

        private void SetPaused(bool paused)
        {
            pausePanel.SetActive(paused);
            playerInput.GameplayEnabled = !paused;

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