using UnityEngine;

namespace PixelPlatformer
{
    public class PatrolPlatform : MovingPlatform
    {
        [Header("Path")]
        [SerializeField] private float _speed = 2f;
        [SerializeField] private Transform[] _pathTransforms;
        [SerializeField] private float _waitDuration = 1f;

        [Header("Animation")]
        [SerializeField] private SingleClipAnimator _moveClip;

        private float _waitTime;
        private bool _isCountingDown;
        private int _targetIndex;
        private int _direction = 1; // 1 = heading towards the last point, -1 = heading back to the first

        protected override void Awake()
        {
            base.Awake();

            _waitTime = _waitDuration;
            transform.position = _pathTransforms[0].position;
            _moveClip.PlayClip();
            _targetIndex = 1; // we start at point 0, so head to point 1 first
        }

        private void FixedUpdate()
        {
            if (_pathTransforms == null || _pathTransforms.Length < 2) return;

            // wait at the first/last point while the countdown runs
            if (_isCountingDown)
            {
                _waitTime -= Time.fixedDeltaTime;

                if (_waitTime <= 0f)
                    _isCountingDown = false;

                return;
            }

            Transform targetTransform = _pathTransforms[_targetIndex];

            if (targetTransform == null) return;

            // keep moving until we reach the current target point
            if (!Move(targetTransform.position, _speed)) return;

            if (_targetIndex == _pathTransforms.Length - 1)
            {
                // reached the last point: turn around and wait
                _direction = -1;
                StartCountdown();
            }
            else if (_targetIndex == 0)
            {
                // back at the first point: turn around and wait
                _direction = 1;
                StartCountdown();
            }

            // pick the next point (intermediate points just pass through)
            _targetIndex += _direction;
        }

        private void StartCountdown()
        {
            _isCountingDown = true;
            _waitTime = _waitDuration;
        }
    }
}