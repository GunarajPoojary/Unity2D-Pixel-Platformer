using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(Collider2D))]
    public class Trampoline : MonoBehaviour
    {
        [SerializeField] private SingleClipAnimator _jumpClipAnimator;
        [SerializeField] private float _bounceForce = 35f;

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.TryGetComponent(out IBouncable bouncable))
            {
                bouncable.Bounce(_bounceForce);
                _jumpClipAnimator.PlayClip();
            }
        }
    }
}