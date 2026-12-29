using System.Collections;
using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(Animator), typeof(Collider2D), typeof(EnemyHittable))]
    public class GhostController : MonoBehaviour
    {
        private static readonly int AppearID = Animator.StringToHash("appear");
        private static readonly int DisappearID = Animator.StringToHash("disappear");

        [Header("Visibility")]
        [SerializeField] private float _visibleTime = 3f;
        [SerializeField] private float _hiddenTime = 3f;

        [Header("Movement")]
        [SerializeField] private float _runSpeed = 2f;
        [SerializeField] private float _patrolOffsetX;
        [SerializeField] private float _patrolWidth = 8f;
        [SerializeField] private float _bodyHalfWidth = 0.5f;

        private Animator _animator;
        private SpriteRenderer _renderer;
        private Collider2D _collider;
        private EnemyHittable _hittable;

        private Coroutine _visibilityRoutine;
        private WaitForSeconds _visibleDuration;
        private WaitForSeconds _hiddenDuration;

        private float _patrolCenterX;
        private bool _isAlive = true;

        public bool IsFacingLeft
        {
            get { return !_renderer.flipX; }
        }

        #region Unity API Methods
        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _renderer = GetComponent<SpriteRenderer>();
            _collider = GetComponent<Collider2D>();
            _hittable = GetComponent<EnemyHittable>();

            _visibleDuration = new WaitForSeconds(_visibleTime);
            _hiddenDuration = new WaitForSeconds(_hiddenTime);
        }

        private void OnEnable()
        {
            _hittable.OnStomp += HandleStomp;
        }

        private void OnDisable()
        {
            _hittable.OnStomp -= HandleStomp;
        }

        private void Start()
        {
            _patrolCenterX = transform.position.x + _patrolOffsetX;
            _visibilityRoutine = StartCoroutine(VisibilityRoutine());
        }

        private void Update()
        {
            if(!_isAlive) return;
            
            Run();
            CheckPatrolEnd();
        }
        #endregion

        #region Visibility
        private IEnumerator VisibilityRoutine()
        {
            while (_isAlive)
            {
                yield return _visibleDuration;

                _collider.enabled = false;
                _animator.SetTrigger(DisappearID);

                yield return _hiddenDuration;

                _collider.enabled = true;
                _renderer.enabled = true;
                _animator.SetTrigger(AppearID);
            }
        }
        #endregion

        public void OnDisappear()
        {
            _renderer.enabled = false;
        }

        #region Movement
        private void Run()
        {
            Vector3 direction = IsFacingLeft ? Vector3.left : Vector3.right;
            transform.position += _runSpeed * Time.deltaTime * direction;
        }

        private void CheckPatrolEnd()
        {
            float minX = _patrolCenterX - _patrolWidth * 0.5f + _bodyHalfWidth;
            float maxX = _patrolCenterX + _patrolWidth * 0.5f - _bodyHalfWidth;

            Vector3 position = transform.position;

            if (IsFacingLeft && position.x <= minX)
            {
                position.x = minX;
                transform.position = position;
                Turn();
            }
            else if (!IsFacingLeft && position.x >= maxX)
            {
                position.x = maxX;
                transform.position = position;
                Turn();
            }
        }

        private void Turn()
        {
            _renderer.flipX = !_renderer.flipX;
        }
        #endregion

        private void HandleStomp()
        {
            if (_visibilityRoutine != null)
                StopCoroutine(_visibilityRoutine);

            _isAlive = false;
            // make sure a pending trigger can't override the hit animation
            _animator.ResetTrigger(AppearID);
            _animator.ResetTrigger(DisappearID);

            enabled = false;
        }

        private void OnDrawGizmosSelected()
        {
            float centerX = Application.isPlaying ? _patrolCenterX : transform.position.x + _patrolOffsetX;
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