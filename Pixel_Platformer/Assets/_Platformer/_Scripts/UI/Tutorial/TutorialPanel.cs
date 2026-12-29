using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace PixelPlatformer
{
    public class TutorialPanel : MonoBehaviour
    {
        [Serializable]
        private class ClipLabelPair
        {
            public VideoClip clip;
            public string videoFileName;
            public string label;
        }

        [SerializeField] private ClipLabelPair[] _clipLabelPairs;
        [SerializeField] private VideoPlayer _videoPlayer;

        [SerializeField] private PanelScaleTween _panelScaleTween;
        [SerializeField] private Button _previousButton;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private TMP_Text _guideLabel;

        [Header("Overlay")]
        [SerializeField] private CanvasGroup _overlayCanvasGroup;
        [SerializeField] private float _overlayFadeDuration = 0.5f;

        private int _currentClipIndex;
        private bool _isOpen;

        public event Action OnOpened;
        public event Action OnClosed;

        public void Init()
        {
            _isOpen = false;
            _videoPlayer.audioOutputMode = VideoAudioOutputMode.None; // browsers can block autoplay with sound
            SetClip(0);
            _videoPlayer.Stop();
        }

        private void OnEnable()
        {
            _videoPlayer.errorReceived += HandleVideoError;
            _previousButton.onClick.AddListener(PlayPreviousClip);
            _nextButton.onClick.AddListener(PlayNextClip);
            _closeButton.onClick.AddListener(Hide);
        }

        private void OnDisable()
        {
            _videoPlayer.errorReceived -= HandleVideoError;
            _previousButton.onClick.RemoveListener(PlayPreviousClip);
            _nextButton.onClick.RemoveListener(PlayNextClip);
            _closeButton.onClick.RemoveListener(Hide);
        }

        private void HandleVideoError(VideoPlayer source, string message)
        {
            Debug.LogError($"Tutorial video failed: {message} ({source.url})", this);
        }

        public void Show()
        {
            if (_isOpen) return;
            _isOpen = true;

            OnOpened?.Invoke();
            ShowOverlay();

            _videoPlayer.Play();
            _panelScaleTween.PlayOpen();
        }

        public void Hide()
        {
            if (!_isOpen) return;
            _isOpen = false;

            OnClosed?.Invoke();
            HideOverlay();

            _panelScaleTween.PlayClose(() =>
            {
                _videoPlayer.Stop();
            });
        }

        public void Toggle()
        {
            if (_isOpen)
                Hide();
            else
                Show();
        }

        private void SetClip(int index)
        {
            _currentClipIndex = index;
            // WebGL can't play VideoClip assets, so stream the file by URL
            _videoPlayer.source = VideoSource.Url;
            _videoPlayer.url = $"{Application.streamingAssetsPath}/{_clipLabelPairs[index].videoFileName}";

            _guideLabel.text = _clipLabelPairs[index].label;

            _previousButton.gameObject.SetActive(index > 0);
            _nextButton.gameObject.SetActive(index < _clipLabelPairs.Length - 1);
        }

        private void PlayClip(int index)
        {
            SetClip(index);
            _videoPlayer.Play();
        }

        private void PlayNextClip()
        {
            PlayClip(_currentClipIndex + 1);
        }

        private void PlayPreviousClip()
        {
            PlayClip(_currentClipIndex - 1);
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