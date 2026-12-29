using UnityEngine;

namespace PixelPlatformer
{
    public class Spikes : MonoBehaviour
    {
        private void OnCollisionEnter2D(Collision2D col)
        {
            if (!col.collider.TryGetComponent<IHittable>(out var hittable)
                || !hittable.IsHittable)
                return;

            hittable.TakeHit(transform);
        }
    }
}