using UnityEngine;

namespace PixelPlatformer
{
    public class RiderActivatedPlatform : MovingPlatform
    {
        [Header("Path")]
        [SerializeField] private float _speed = 2f;
        [SerializeField] private Transform[] _pathTransforms;

        [Header("Animation")]
        [SerializeField] private SingleClipAnimator _moveClip;

        private Vector2[] _points;       // path point positions, cached at start
        private float[] _pointDistances; // distance along the path at each point
        private float _totalLength;
        private float _distance;         // how far along the path the platform is (0 = first point)
        private bool _isMoving;

        protected override void Awake()
        {
            base.Awake();

            transform.position = _pathTransforms[0].position;

            BuildPath();
        }

        private void BuildPath()
        {
            _points = new Vector2[_pathTransforms.Length];
            _pointDistances = new float[_pathTransforms.Length];

            for (int i = 0; i < _pathTransforms.Length; i++)
            {
                _points[i] = _pathTransforms[i].position;

                if (i > 0)
                    _pointDistances[i] = _pointDistances[i - 1] + Vector2.Distance(_points[i - 1], _points[i]);
            }

            _totalLength = _pointDistances[_pointDistances.Length - 1];
        }

        private void FixedUpdate()
        {
            if (_points == null || _points.Length < 2) return;

            // rider on top: travel to the end of the path (through every point) and stay there
            // no rider: travel back to the start
            float targetDistance = _rider != null ? _totalLength : 0f;

            _distance = Mathf.MoveTowards(_distance, targetDistance, _speed * Time.fixedDeltaTime);

            SetPosition(GetPointAtDistance(_distance));

            // still travelling until it reaches the target distance
            SetMoving(_distance != targetDistance);
        }

        // plays the clip only on the moment movement starts, stops it when movement ends
        private void SetMoving(bool moving)
        {
            if (_isMoving == moving) return;

            _isMoving = moving;

            if (moving)
            {
                _moveClip.PlayClip();
                return;
            }

            _moveClip.StopClip();

            // go back to the idle frame
            if (_moveClip._sprites != null && _moveClip._sprites.Length > 0)
                _moveClip._renderer.sprite = _moveClip._sprites[0];
        }

        // converts a distance along the path into a world position
        private Vector2 GetPointAtDistance(float distance)
        {
            for (int i = 1; i < _points.Length; i++)
            {
                if (distance <= _pointDistances[i])
                {
                    float segmentLength = _pointDistances[i] - _pointDistances[i - 1];

                    if (segmentLength <= 0f) return _points[i];

                    float t = (distance - _pointDistances[i - 1]) / segmentLength;
                    return Vector2.Lerp(_points[i - 1], _points[i], t);
                }
            }

            return _points[_points.Length - 1];
        }
    }
}