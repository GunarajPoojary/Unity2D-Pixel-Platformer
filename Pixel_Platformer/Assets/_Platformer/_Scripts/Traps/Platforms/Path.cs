#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PixelPlatformer
{
    public class Path : MonoBehaviour
    {
        [SerializeField] private GameObject _chainPrefab;
        [SerializeField] private float _chainSpacing = 0.5f;
        [SerializeField] private Transform[] _pathPoints;

        [ContextMenu("Build Chain Path")]
        private void RebuildChain()
        {
            if (_chainPrefab == null || _pathPoints == null || _pathPoints.Length < 2 || _chainSpacing <= 0f)
                return;

            Transform chainsRoot = transform.Find("ChainRoot");

            if (chainsRoot == null)
            {
                chainsRoot = new GameObject("ChainRoot").transform;
                chainsRoot.SetParent(transform);
            }

            for (int i = chainsRoot.childCount - 1; i >= 0; i--)
                DestroyImmediate(chainsRoot.GetChild(i).gameObject);

            // First chain link
            GameObject firstLink = PrefabUtility.InstantiatePrefab(_chainPrefab, chainsRoot) as GameObject;

            if (firstLink == null) return;

            firstLink.transform.position = _pathPoints[0].position;

            float distance = 0f;

            for (int i = 0; i < _pathPoints.Length - 1; i++)
            {
                if (_pathPoints[i] == null || _pathPoints[i + 1] == null) return;

                Vector3 start = _pathPoints[i].position;
                Vector3 end = _pathPoints[i + 1].position;
                float length = Vector3.Distance(start, end);

                while (distance + _chainSpacing <= length)
                {
                    distance += _chainSpacing;

                    GameObject link = PrefabUtility.InstantiatePrefab(_chainPrefab, chainsRoot) as GameObject;

                    if (link == null) return;

                    link.transform.position = Vector3.Lerp(start, end, distance / length);
                }

                distance -= length;
            }

            EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
    }
}

#endif