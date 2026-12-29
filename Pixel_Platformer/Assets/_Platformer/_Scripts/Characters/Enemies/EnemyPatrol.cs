using System;
using UnityEngine;

namespace PixelPlatformer
{
    /// <summary>
    /// Handles patrolling
    /// </summary>
    [RequireComponent(typeof(Collider2D), typeof(Animator), typeof(SpriteRenderer))]
    public class EnemyPatrol : MonoBehaviour
    {
        private static readonly int RunID = Animator.StringToHash("isRun");

        [SerializeField] private float _patrolSpeed = 3f;
        [SerializeField] private float _idleTime = 2f;

        [SerializeField] private float _patrolWidth = 8f;
        [SerializeField] private float _bodyHalfWidth = 0.5f;

        private SpriteRenderer _renderer;
        private Animator _animator;

        private float _patrolCenterX;
        private bool _canPatrol;
        private bool _isPaused;
        private bool _isIdling;
        private float _idleTimer;
        private Vector3 _patrolDirection = Vector3.left;

        public bool IsFacingLeft { get { return _patrolDirection.x < 0f; } }

        public float PatrolWidth { get { return _patrolWidth; } }
        public float PatrolCenterX { get { return _patrolCenterX; } }

        private void Awake()
        {
            // must be fetched here: OnValidate only runs in the Editor, never in a build
            _renderer = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();

            _patrolCenterX = transform.position.x;
        }

        private void Start()
        {
            // flipX = false -> facing left, flipX = true -> facing right
            StartPatroling(!_renderer.flipX);
        }

        private void Update()
        {
            bool isPatrolling = _canPatrol && !_isPaused;

            if (!isPatrolling) return;

            if (_isIdling)
            {
                HandleIdling();
                return;
            }

            Patrol();
        }

        public void StartPatroling(bool isFacingLeft)
        {
            _canPatrol = true;
            _isPaused = false;
            _isIdling = false;

            _patrolDirection = isFacingLeft ? Vector3.left : Vector3.right;
            _renderer.flipX = !isFacingLeft;

            // the Animator may have been disabled by another script (e.g. while attacking)
            _animator.enabled = true;
            _animator.SetBool(RunID, true);
        }

        // Cancels the patrol completely (stomped, dead, or handing over to another animation)
        public void StopPatrol()
        {
            _canPatrol = false;
            _isPaused = false;
            _isIdling = false;

            _animator.SetBool(RunID, false);
        }

        private void Patrol()
        {
            transform.position += _patrolSpeed * Time.deltaTime * _patrolDirection;

            float minX = _patrolCenterX - (_patrolWidth / 2f) + _bodyHalfWidth;
            float maxX = _patrolCenterX + (_patrolWidth / 2f) - _bodyHalfWidth;

            Vector3 position = transform.position;
            bool reachedEnd = false;

            if (IsFacingLeft && position.x <= minX)
            {
                position.x = minX;
                reachedEnd = true;
            }
            else if (!IsFacingLeft && position.x >= maxX)
            {
                position.x = maxX;
                reachedEnd = true;
            }

            if (!reachedEnd) return;

            // snap to the boundary so the enemy never overshoots
            transform.position = position;
            StartIdling();
        }

        private void StartIdling()
        {
            _isIdling = true;
            _idleTimer = _idleTime;

            _animator.SetBool(RunID, false);
        }

        private void HandleIdling()
        {
            _idleTimer -= Time.deltaTime;

            if (_idleTimer > 0f) return;

            _isIdling = false;
            Turn();
            _animator.SetBool(RunID, true);
        }

        private void Turn()
        {
            _patrolDirection = -_patrolDirection;
            _renderer.flipX = !IsFacingLeft;
        }

        private void OnDrawGizmosSelected()
        {
            float centerX = Application.isPlaying ? _patrolCenterX : transform.position.x;
            float y = transform.position.y;

            Vector3 left = new Vector3(centerX - _patrolWidth * 0.5f, y, 0f);
            Vector3 right = new Vector3(centerX + _patrolWidth * 0.5f, y, 0f);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(left, right);
            Gizmos.DrawWireSphere(left, 0.15f);
            Gizmos.DrawWireSphere(right, 0.15f);
        }
    }
}