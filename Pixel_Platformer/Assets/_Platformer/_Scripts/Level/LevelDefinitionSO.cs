using UnityEngine;

namespace PixelPlatformer
{
    [CreateAssetMenu(menuName = "Level Data", fileName = "Data/Level")]
    public class LevelDefinitionSO : ScriptableObject
    {
        [field: SerializeField] public int LevelIndex { get; private set; }
        [field: SerializeField] public Sprite LevelIcon { get; private set; }
        [field: SerializeField] public SceneReference LevelScene { get; private set; }
    }
}