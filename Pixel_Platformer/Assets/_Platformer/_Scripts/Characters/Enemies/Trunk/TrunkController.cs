using UnityEngine;

namespace PixelPlatformer
{
    /// <summary>
    /// Patrols using EnemyPatrol. When the player enters the patrol zone it stops
    /// patrolling, hands the sprite over to the Animator and shoots (like Plant).
    /// When the player leaves, the Animator is disabled and patrolling starts again.
    /// </summary>
    [RequireComponent(typeof(EnemyPatrol), typeof(EnemyHittable))]
    public class TrunkController : MonoBehaviour
    {
        private static readonly int AttackID = Animator.StringToHash("attack");

        [Header("Detection")]
        [SerializeField] private LayerMask _playerMask;
        [Tooltip("Width of the detection box, centered on the trunk's start position. Clamped to the patrol width.")]
        [SerializeField] private float _detectWidth = 4f;
        [SerializeField] private float _detectHeight = 1f;
        [SerializeField] private float _detectOffsetY;

        [Header("Shooting")]
        [SerializeField] private Transform _muzzle;
        [SerializeField] private BulletPool _bulletPool;

        [Header("Visuals")]
        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private EnemyPatrol _patrol;

        private EnemyHittable _hitHandler;
        private bool _isAttacking;

        // flipX = false -> facing left (same convention as EnemyPatrol)
        private bool IsFacingLeft
        {
            get { return !_renderer.flipX; }
        }

        private Vector2 FacingDir
        {
            get { return IsFacingLeft ? Vector2.left : Vector2.right; }
        }

        #region Unity API Methods
        private void Awake()
        {
            _patrol = GetComponent<EnemyPatrol>();
            _hitHandler = GetComponent<EnemyHittable>();

            _animator = GetComponent<Animator>();

            _renderer = GetComponent<SpriteRenderer>();

            if (_bulletPool == null)
                Debug.LogError($"{nameof(TrunkController)}: BulletPool is not assigned.", this);

            // EnemyPatrol's run/idle clips own the sprite while patrolling
            _animator.enabled = false;
        }

        private void OnEnable()
        {
            _hitHandler.OnStomp += HandleStomp;
        }

        private void OnDisable()
        {
            _hitHandler.OnStomp -= HandleStomp;
        }

        private void Update()
        {
            // the attack clip decides when to continue or stop (see OnAttackFinished)
            if (_isAttacking) return;

            if (IsPlayerInSight())
                StartAttack();
        }
        #endregion

        #region Attack
        private void StartAttack()
        {
            _isAttacking = true;

            // stops movement and the run/idle clip so the Animator can draw the sprite
            _patrol.StopPatrol();

            _animator.enabled = true;
            _animator.SetTrigger(AttackID);
        }

        // animation Event, last frame of the attack clip
        public void OnAttackFinished()
        {
            if (!_isAttacking) return;

            if (IsPlayerInSight())
                _animator.SetTrigger(AttackID); // player still there, attack again
            else
                EndAttack(); // player gone, back to patrolling
        }

        private void EndAttack()
        {
            _isAttacking = false;

            _animator.ResetTrigger(AttackID);
            _animator.enabled = false;

            // continue patrolling in the direction the trunk is currently facing
            _patrol.StartPatroling(IsFacingLeft);
        }

        // Called by an Animation Event on the attack clip
        public void Shoot()
        {
            if (_bulletPool == null) return;

            Vector3 pos = (Vector2)transform.position + MuzzleOffset();

            Bullet bullet = _bulletPool.GetBullet(pos, Quaternion.identity);
            if (bullet != null)
                bullet.Launch(FacingDir);
        }

        private Vector2 MuzzleOffset()
        {
            if (_muzzle == null)
                return Vector2.zero;

            Vector2 local = _muzzle.localPosition;
            return new Vector2(IsFacingLeft ? local.x : -local.x, local.y);
        }
        #endregion

        private void HandleStomp()
        {
            _isAttacking = false;
            _patrol.StopPatrol();

            _animator.ResetTrigger(AttackID);

            // let EnemyHittable's hit clip show without the Animator overwriting it
            _animator.enabled = false;
            enabled = false;
        }

        #region Detection
        // Detection box is centered on the trunk's original position (the patrol center),
        // which EnemyPatrol records once at Awake, so the box never moves at runtime.
        // Its width is set in the editor and never goes past the patrol width.
        private Vector2 DetectCenter()
        {
            return new Vector2(_patrol.PatrolCenterX, _patrol.transform.position.y + _detectOffsetY);
        }

        private Vector2 DetectSize()
        {
            return new Vector2(Mathf.Min(_detectWidth, _patrol.PatrolWidth), _detectHeight);
        }

        private bool IsPlayerInSight()
        {
            Collider2D player = Physics2D.OverlapBox(DetectCenter(), DetectSize(), 0f, _playerMask);
            if (player == null) return false;

            // only react to the player in front of the trunk, not behind it
            float dx = player.bounds.center.x - transform.position.x;
            return IsFacingLeft ? dx < 0f : dx > 0f;
        }
        #endregion

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(DetectCenter(), DetectSize());
        }
    }
}