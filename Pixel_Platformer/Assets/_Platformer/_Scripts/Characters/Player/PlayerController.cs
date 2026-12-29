using System;
using System.Collections;
using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(PlayerInput), typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour, IFollowTargetProvider, IBouncable, IHittable, IRideable
    {
        [Header("SFX Clips")]
        [SerializeField] private AudioClip _jumpClip;
        [SerializeField] private AudioClip _landClip;
        [SerializeField] private AudioClip _hurtClip;

        [SerializeField] private PlayerRenderer _renderer;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private PlayerInput _input;

        [SerializeField] private float _bodyCenter = 0.786f; // got it from boxcollider
        [SerializeField] private Transform _cameraFollowTarget;
        [SerializeField] private AudioClip _playerHitSound;
        [SerializeField] private float _despawnMoveSpeed = 0.3f;
        [SerializeField] private float _stompImpactForce = 20f;
        [SerializeField] private float _hitImpactForce = 10f;

        private bool _canFollowTarget = true;
        private bool _isHittable = true;
        private Collider2D _collider;

        public bool MovementEnabled { get; private set; } = true;

        public Transform CameraFollowTarget { get { return _cameraFollowTarget; } }
        public int LookDirection { get { return _movement.LookDirection; } }
        public bool CanFollowTarget { get { return _canFollowTarget; } }

        public bool IsHittable { get { return _isHittable; } }

        public event Action OnFirstMove;

        #region Unity API Methods
        private void Awake()
        {
            _input = GetComponent<PlayerInput>();
            _collider = GetComponent<Collider2D>();
        }

        private void OnEnable()
        {
            _movement.OnMove += HandleMove;
            _movement.OnTurn += HandleTurn;
            _movement.OnFall += HandleFall;
            _movement.OnLand += HandleLand;
            _movement.OnJump += HandleJump;
            _movement.OnWallSlide += HandleWallSlide;

            _input.OnJumpPerformed += HandleJumpPerformed;
            _input.OnJumpCanceled += HandleJumpCanceled;
        }

        private void OnDisable()
        {
            _movement.OnMove -= HandleMove;
            _movement.OnTurn -= HandleTurn;
            _movement.OnFall -= HandleFall;
            _movement.OnLand -= HandleLand;
            _movement.OnJump -= HandleJump;
            _movement.OnWallSlide -= HandleWallSlide;

            _input.OnJumpPerformed -= HandleJumpPerformed;
            _input.OnJumpCanceled -= HandleJumpCanceled;
        }

        private void OnCollisionEnter2D(Collision2D col)
        {
            HandleHittables(col);
            HandleBreakables(col);
        }

        private void Update()
        {
            _renderer.Move(_movement.IsRunning);

            bool isFallingOffScreen = _movement.LinearVelocity.y < 0f && IsOutOfView();
            if (isFallingOffScreen)
            {
                GameEvents.Publish(new PlayerDiedEventData());
                gameObject.SetActive(false);
            }
        }

        private void FixedUpdate()
        {
            HandlePhysicsUpdate();
        }
        #endregion

        public void TakeHit(Transform source)
        {
            MovementEnabled = false;
            GameEvents.Publish(new CameraShakeEventData());

            _collider.enabled = false;
            _renderer.SetSortingOrder(50);

            Vector2 normal = (source.position - transform.position).normalized;

            int hitDirection = normal.x > 0 ? -1 : 1;

            _movement.ApplyHitImpact(hitDirection);

            _canFollowTarget = false;
            _renderer.TriggerHit();

            AudioManager.Instance.PlaySFX(_hurtClip);
        }

        public void Bounce(float bounceForce)
        {
            _movement.PerformBounce(bounceForce);
        }

        public void ResetState()
        {
            _movement.ResetState();

            _canFollowTarget = true;
            _collider.enabled = true;
            _renderer.SetDefaultOrder();
            _renderer.ResetAnimation();
        }

        private void HandleHittables(Collision2D col)
        {
            if (!col.transform.TryGetComponent(out IHittable hittable) || !hittable.IsHittable) return;

            hittable.TakeHit(transform);
        }

        private void HandleBreakables(Collision2D col)
        {
            if (!col.transform.TryGetComponent(out IBreakable breakable) || !breakable.IsBreakable) return;

            // normal points from the other object towards the player
            Vector2 normal = col.GetContact(0).normal;

            breakable.Break(normal);
        }

        #region Movement Handling Methods
        private void HandleMove()
        {
            OnFirstMove?.Invoke();
        }

        private void HandleTurn(bool turn)
        {
            _renderer.Turn(turn);
        }

        private void HandleFall()
        {
            _renderer.Fall();
        }

        private void HandleLand()
        {
            AudioManager.Instance.PlaySFX(_landClip);
            _renderer.Land();
        }

        private void HandleJump()
        {
            _renderer.Jump();
            AudioManager.Instance.PlaySFX(_jumpClip);
            OnFirstMove?.Invoke();
        }

        private void HandleWallSlide(bool slide)
        {
            _renderer.SlideWall(slide);
        }

        private void HandleJumpCanceled()
        {
            _movement.CutJump();
        }

        private void HandleJumpPerformed()
        {
            _movement.BufferJump();
        }
        #endregion

        public void SetPosition(Vector3 pos)
        {
            pos.y -= _bodyCenter;
            transform.position = pos;
        }

        public void DespawnAt(Vector3 position, Action onComplete)
        {
            MovementEnabled = false;
            StartCoroutine(DespawnRoutine(position, onComplete));
            _renderer.Jump();
        }

        public void Spawn()
        {
            gameObject.SetActive(true);
            ResetState();
            _renderer.Turn(true);
            _renderer.Fall();
            MovementEnabled = true;
        }

        public void Despawn()
        {
            gameObject.SetActive(false);
        }

        public void ToggleInput(bool toggle)
        {
            _input.InputEnabled = toggle;
        }

        private void HandlePhysicsUpdate()
        {
            if (!MovementEnabled) return;

            _movement.HandleMovement(_input.MoveInput);
            _movement.ApplyMovement();
        }

        private bool IsOutOfView()
        {
            // viewport co-ordinate origin is (0,0) which is bottom left corner and top right corner is (1,1)
            // convert world position to viewport co-ordinate and then check if that value is less than 0 which is viewport bottom bound
            return Camera.main.WorldToViewportPoint(transform.position).y < 0f;
        }

        private IEnumerator DespawnRoutine(Vector3 position, Action onComplete)
        {
            position.y -= _bodyCenter;
            while (!_movement.StepTowards(position, _despawnMoveSpeed))
                yield return null;

            gameObject.SetActive(false);
            onComplete?.Invoke();
        }

        #region IRideable Method
        public void Ride(Vector2 delta)
        {
            _movement.Ride(delta);
        }
        #endregion
    }
}