using System;
using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlantController : MonoBehaviour
    {
        private static readonly int AttackID = Animator.StringToHash("attack");

        [SerializeField] private LayerMask _playerMask;
        [SerializeField] private float _detectRange = 8f;
        [SerializeField] private float _detectHeight = 1f;

        [SerializeField] private Transform _muzzle;
        [SerializeField] private BulletPool _bulletPool;

        private Animator _animator;
        private SpriteRenderer _renderer;
        private EnemyHittable _hittable;
        private bool _isAttacking;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _renderer = GetComponent<SpriteRenderer>();
            _hittable = GetComponent<EnemyHittable>();

            if (_bulletPool == null)
                Debug.LogError($"{nameof(PlantController)}: BulletPool is not assigned.", this);
        }

        private void OnEnable()
        {
            _hittable.OnStomp += HandleStomp;
        }
        private void OnDisable()
        {
            _hittable.OnStomp -= HandleStomp;
        }

        private void HandleStomp()
        {
            _animator.ResetTrigger(AttackID);

            _animator.enabled = false;
            enabled = false;
        }

        private void Update()
        {
            // wait for the current attack to finish before deciding again
            if (_isAttacking) return;

            if (IsPlayerInSight())
                StartAttack();
        }

        private void StartAttack()
        {
            _isAttacking = true;
            _animator.SetTrigger(AttackID);
        }

        private bool IsPlayerInSight()
        {
            Vector2 origin = (Vector2)transform.position + MuzzleOffset();
            RaycastHit2D hit = Physics2D.BoxCast(origin, new Vector2(0.05f, _detectHeight), 0f,
                !_renderer.flipX ? Vector2.left : Vector2.right, _detectRange, _playerMask);

            return hit.collider != null && (_playerMask.value & (1 << hit.collider.gameObject.layer)) != 0;
        }

        public void Shoot()
        {
            Vector3 pos = (Vector2)transform.position + MuzzleOffset();

            Bullet bullet = _bulletPool.GetBullet(pos, Quaternion.identity);
            bullet.Launch(!_renderer.flipX ? Vector2.left : Vector2.right);
        }

        // animation event, last frame of the attack clip
        public void OnAttackFinished()
        {
            _isAttacking = false;
        }

        private Vector2 MuzzleOffset()
        {
            if (_muzzle == null)
                return Vector2.zero;

            return new Vector2(!_renderer.flipX ? _muzzle.localPosition.x : -_muzzle.localPosition.x, _muzzle.localPosition.y);
        }

        private void OnDrawGizmosSelected()
        {
            bool left = _renderer == null || !_renderer.flipX;
            Vector2 local = _muzzle != null ? (Vector2)_muzzle.localPosition : Vector2.zero;
            Vector2 offset = new Vector2(left ? local.x : -local.x, local.y);
            Vector3 origin = transform.position + (Vector3)offset;
            Vector3 dir = left ? Vector3.left : Vector3.right;

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(origin + dir * (_detectRange * 0.5f), new Vector3(_detectRange, _detectHeight, 0f));
            Gizmos.DrawWireSphere(origin, 0.1f);
        }
    }
}