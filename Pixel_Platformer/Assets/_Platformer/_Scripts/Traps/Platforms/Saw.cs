using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class Saw : MonoBehaviour
    {
        [Header("Path")]
        [SerializeField] private Transform[] _pathTransforms;
        [SerializeField] private bool _isLoop; // true = closed loop, false = ping pong
        [SerializeField] private float _speed = 2f;

        [Header("Hit")]
        [SerializeField] private LayerMask _targetMask;

        [Header("Animation")]
        [SerializeField] private SingleClipAnimator _spinClip;

        private int _targetIndex;
        private int _direction = 1;

        private void Awake()
        {
            if (_pathTransforms == null || _pathTransforms.Length < 2) return;

            // start on the first point and head to the second
            SetPosition(_pathTransforms[0].position);
            _targetIndex = 1;

            _spinClip.PlayClip();
        }

        private void Update()
        {
            if (_pathTransforms == null || _pathTransforms.Length < 2) return;

            Transform target = _pathTransforms[_targetIndex];

            if (target == null) return;

            Vector2 targetPos = target.position;
            Vector2 next = Vector2.MoveTowards(transform.position, targetPos, _speed * Time.deltaTime);

            SetPosition(next);

            if (next == targetPos)
                NextTarget();
        }

        private void NextTarget()
        {
            int last = _pathTransforms.Length - 1;

            if (_isLoop)
            {
                // closed loop: after the last point go straight back to the first
                _targetIndex = (_targetIndex + 1) % _pathTransforms.Length;
                return;
            }

            // ping pong: turn around at both ends
            if (_targetIndex == last) _direction = -1;
            else if (_targetIndex == 0) _direction = 1;

            _targetIndex += _direction;
        }

        private void SetPosition(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            TryHit(col);
        }

        private void TryHit(Collider2D col)
        {
            if ((_targetMask.value & (1 << col.gameObject.layer)) == 0) return;

            if (!col.TryGetComponent<IHittable>(out var hittable) || !hittable.IsHittable)
                return;

            hittable.TakeHit(transform);
        }
    }
}