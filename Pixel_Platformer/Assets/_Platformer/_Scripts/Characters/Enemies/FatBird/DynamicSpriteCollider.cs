using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public class DynamicSpriteCollider : MonoBehaviour
    {
        private BoxCollider2D _collider;
        private SpriteRenderer _renderer;

        private void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void LateUpdate()
        {
            var currentSprite = _renderer.sprite;

            if (currentSprite == null) return;

            var bounds = currentSprite.bounds;

            _collider.size = bounds.size;

            // Align collider bottom with sprite bottom
            _collider.offset = new Vector2(
                bounds.center.x,
                bounds.min.y + bounds.size.y / 2f
            );
        }
    }
}