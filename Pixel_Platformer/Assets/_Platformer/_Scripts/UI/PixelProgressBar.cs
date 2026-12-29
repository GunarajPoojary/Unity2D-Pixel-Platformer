using UnityEngine;
using UnityEngine.UI;

namespace PixelPlatformer
{
    /// <summary>
    /// Displays progress using sprites from a horizontal progress bar spritesheet.
    /// Each sprite represents a different progress state.
    /// </summary>
    public class PixelProgressBar : MonoBehaviour
    {
        [SerializeField] Image _barImage;

        [Tooltip("Use Sprites from same Sprite Sheet")]
        [SerializeField] private Sprite[] _sprites;

        /// <summary>
        /// Updates the progress bar sprite based on the normalized progress value.
        /// The input value is clamped between 0 and 1.
        /// </summary>
        /// <param name="progressValue">
        /// Normalized progress value, where 0 represents empty and 1 represents full progress.
        /// </param>
        public void SetProgress01(float progressValue)
        {
            // clamp the input between 0 and 1
            progressValue = Mathf.Clamp01(progressValue);

            // convert input to sprite index
            int index = (int)((_sprites.Length - 1) * progressValue);

            _barImage.sprite = _sprites[index];
        }
    }
}