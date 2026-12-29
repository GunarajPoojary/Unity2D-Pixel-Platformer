using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PixelPlatformer
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private PanelScaleTween _panelScaleTween;

        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private Button _quitButton;

        [SerializeField] private ConfirmDialog _confirmDialog;
        [SerializeField] private Toaster _toaster;

        [SerializeField] private SettingsPanel _settingsPanel;

        [Header("Overlay")]
        [SerializeField] private CanvasGroup _overlayCanvasGroup;
        [SerializeField] private float _overlayFadeDuration = 0.5f;

        private Action _onConfirmed;
        private Action _onCancelled;

        private void Start()
        {
            _settingsPanel.PlayClose();

            _overlayCanvasGroup.alpha = 0f;
            _overlayCanvasGroup.blocksRaycasts = false;
        }

        private void OnEnable()
        {
            _resumeButton.onClick.AddListener(ResumeGame);
            _settingsButton.onClick.AddListener(OpenSettings);
            _mainMenuButton.onClick.AddListener(GoToMainMenu);
            _settingsPanel.OnCloseClicked += CloseSettings;
            _quitButton.onClick.AddListener(QuitGame);
            _settingsPanel.EraseRequested += HandleDataEraseRequest;

            _confirmDialog.OnConfirmQuit += HandleConfirm;
            _confirmDialog.OnCancelQuit += HandleCancel;
        }

        private void OnDisable()
        {
            _resumeButton.onClick.RemoveListener(ResumeGame);
            _settingsButton.onClick.RemoveListener(OpenSettings);
            _mainMenuButton.onClick.RemoveListener(GoToMainMenu);
            _settingsPanel.OnCloseClicked -= CloseSettings;
            _quitButton.onClick.RemoveListener(QuitGame);
            _settingsPanel.EraseRequested -= HandleDataEraseRequest;

            _confirmDialog.OnConfirmQuit -= HandleConfirm;
            _confirmDialog.OnCancelQuit -= HandleCancel;
        }

        public void Open(Action onComplete = null)
        {
            ShowOverlay();
            _panelScaleTween.PlayOpen(() =>
            {
                onComplete?.Invoke();
            });
        }

        public void Close(Action onComplete = null)
        {
            HideOverlay();
            _panelScaleTween.PlayClose(() =>
            {
                onComplete?.Invoke();
            });
        }

        private void ResumeGame()
        {
            GameplayManager.Instance.ResumeGame();
        }

        private void OpenSettings()
        {
            _panelScaleTween.PlayClose(() =>
            {
                _settingsPanel.PlayOpen();
            });
        }

        private void CloseSettings()
        {
            _panelScaleTween.PlayOpen();
        }

        private void GoToMainMenu()
        {
            _panelScaleTween.PlayClose();
            AskConfirmation("Go to Main Menu? Your progress in this level will be lost.",
                            onConfirmed: () => GameManager.Instance.GoToMainMenu(),
                            onCancelled: () => Open());
        }

        private void QuitGame()
        {
            _panelScaleTween.PlayClose();
            AskConfirmation("Are you sure you want to quit?",
                            onConfirmed: () => GameManager.Instance.QuitGame(),
                            onCancelled: () => Open());
        }

        private void HandleDataEraseRequest()
        {
            _settingsPanel.PlayClose();
            AskConfirmation("This will erase your progress and take you to the Main Menu. Are you sure?",
                            onConfirmed: EraseDataAndGoToMainMenu,
                            onCancelled: () => _settingsPanel.PlayOpen());
        }

        private void AskConfirmation(string message, Action onConfirmed, Action onCancelled)
        {
            _onConfirmed = onConfirmed;
            _onCancelled = onCancelled;
            _confirmDialog.PlayOpen(message);
        }

        private void HandleConfirm()
        {
            _onConfirmed?.Invoke();
        }

        private void HandleCancel()
        {
            _onCancelled?.Invoke();
        }

        private void EraseDataAndGoToMainMenu()
        {
            ProgressionManager.Instance.EraseData();
            _toaster.Show("Progress data erased");
            GameManager.Instance.GoToMainMenu();
        }

        private void ShowOverlay()
        {
            _overlayCanvasGroup.blocksRaycasts = true;
            _overlayCanvasGroup.DOKill();
            _overlayCanvasGroup.DOFade(1f, _overlayFadeDuration).SetLink(_overlayCanvasGroup.gameObject);
        }

        private void HideOverlay()
        {
            _overlayCanvasGroup.blocksRaycasts = false;
            _overlayCanvasGroup.DOKill();
            _overlayCanvasGroup.DOFade(0f, _overlayFadeDuration).SetLink(_overlayCanvasGroup.gameObject);
        }
    }
}