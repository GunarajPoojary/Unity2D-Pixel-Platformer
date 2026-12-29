using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace PixelPlatformer
{
    public class SceneLoader
    {
        public UniTask Load(int index)
        {
            return SceneManager.LoadSceneAsync(index, LoadSceneMode.Additive).ToUniTask();
        }

        public UniTask Unload(int index)
        {
            return SceneManager.UnloadSceneAsync(index).ToUniTask();
        }

        public void SetActive(int index)
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(index));
        }
    }
}