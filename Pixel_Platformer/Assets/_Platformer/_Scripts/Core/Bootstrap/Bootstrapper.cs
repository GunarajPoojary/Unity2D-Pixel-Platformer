using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;

namespace PixelPlatformer
{
    /// <summary>
    /// Entry point which initializes core objects and loads main menu
    /// </summary>
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private SceneReference _mainMenuScene;

        [Header("Prefabs")]
        [SerializeField] private EventSystem _eventSystemPrefab;

        [SerializeField] private AudioManager _audioManagerPrefab;
        [SerializeField] private GameManager _gameManagerPrefab;
        [SerializeField] private ProgressionManager _gameProgressDataManagerPrefab;
        [SerializeField] private SceneController _sceneControllerPrefab;

        [SerializeField] private string[] _tutorialVideos;

        private AudioManager _audioManager;
        private SceneController _sceneController;
        private GameManager _gameManager;
        private ProgressionManager _gameProgressDataManager;

        private async void Start()
        {
            CreateObjects(); // Instantiate core Game Objects

            // Initialize managers
            SetupObjects();

            // load main menu music and tutorial videos at the same time
            UniTask videos = PreloadVideos();
            await _gameManager.PreloadMainMenuMusic();
            await videos;

            await _sceneController.LoadMainMenu();

            _gameManager.PlayMainMenuMusic();
        }

        private UniTask PreloadVideos()
        {
            var downloads = new UniTask[_tutorialVideos.Length];

            for (int i = 0; i < downloads.Length; i++)
                downloads[i] = PreloadVideo(_tutorialVideos[i]);

            return UniTask.WhenAll(downloads);
        }

        // Downloads the file once so the browser can serve it from its cache later
        private async UniTask PreloadVideo(string fileName)
        {
            string url = $"{Application.streamingAssetsPath}/{fileName}";

            // in the Editor and desktop builds the file is already on disk
            if (!url.Contains("://")) return;

            try
            {
                using UnityWebRequest request = UnityWebRequest.Get(url);
                request.timeout = 30;
                await request.SendWebRequest();
            }
            catch (Exception e)
            {
                // a missing video must not stop the game from starting
                Debug.LogWarning($"Could not preload {fileName}: {e.Message}");
            }
        }

        private void SetupObjects()
        {
            _audioManager.LoadData();
            _gameManager.Setup(_sceneController);
            _gameProgressDataManager.Init(_gameManager.TotalLevels);
        }

        private void CreateObjects()
        {
            Transform persistentRoot = new GameObject("Persistent Objects").transform;

            if (EventSystem.current != null)
                Destroy(EventSystem.current.gameObject);

            Instantiate(_eventSystemPrefab, persistentRoot);

            _sceneController = Instantiate(_sceneControllerPrefab, persistentRoot);
            _audioManager = Instantiate(_audioManagerPrefab, persistentRoot);
            _gameManager = Instantiate(_gameManagerPrefab, persistentRoot);
            _gameProgressDataManager = Instantiate(_gameProgressDataManagerPrefab, persistentRoot);

            DontDestroyOnLoad(persistentRoot);
        }
    }
}