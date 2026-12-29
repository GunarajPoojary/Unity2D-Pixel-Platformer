using System;
using System.Collections;
using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(Collider2D), typeof(Animator), typeof(SpriteRenderer))]
    public class EnemyHittable : MonoBehaviour, IHittable
    {
        private static readonly int HitID = Animator.StringToHash("hit");

        private const float NORMAL_THRESHOLD = 0.5f;

        [SerializeField] private float _turnAngle = 15f;
        [SerializeField] private float _jumpHeight = 0.8f;
        [SerializeField] private float _jumpDuration = 0.6f;
        [SerializeField] private float _turnSpeed = 0.2f;
        [SerializeField] private float _fallAcceleration = 1f;
        [SerializeField] private float _fallSpeed = 0.5f;
        [SerializeField] private AudioClip _stompAudioClip;
        private Animator _animator;
        private SpriteRenderer _renderer;

        private Collider2D _collider;
        private bool _isHittable = true;

        private float _currentFallSpeed;
        private float _bounceForce = 20f;

        public bool IsHittable { get { return _isHittable; } }

        public event Action OnStomp;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _animator = GetComponent<Animator>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        public void TakeHit(Transform source)
        {
            if (!_isHittable || source == null) return;

            // direction from this enemy towards whoever touched it
            Vector2 direction = (source.position - transform.position).normalized;

            bool hitFromAbove = direction.y > NORMAL_THRESHOLD;

            if (hitFromAbove)
            {
                // stomp this enemy
                _isHittable = false;
                GameEvents.Publish(new StompedEnemyEventData());
                GameEvents.Publish(new CameraShakeEventData());

                if (_stompAudioClip != null)
                    AudioManager.Instance.PlaySFX(_stompAudioClip);

                OnStomp?.Invoke();
                HandleStomp();

                // bounce the source off our head
                if (source.TryGetComponent(out IBouncable bouncable))
                    bouncable.Bounce(_bounceForce);

                return;
            }
            else
            {
                // side contact then hurt the source
                if (source.TryGetComponent(out IHittable hittable) && hittable.IsHittable)
                    hittable.TakeHit(transform);
            }
        }

        private void HandleStomp()
        {
            _collider.enabled = false;
            _renderer.sortingOrder = 50;

            // OnStomp listeners may have disabled the Animator, make sure the hit animation can play
            _animator.enabled = true;
            _animator.SetTrigger(HitID);

            StartCoroutine(HitRoutine());
        }

        private IEnumerator HitRoutine()
        {
            Vector2 startPos = transform.position;
            float angle = UnityEngine.Random.Range(-_turnAngle, _turnAngle);

            float elapsedTime = 0f;

            // jump
            while (elapsedTime <= _jumpDuration)
            {
                elapsedTime += Time.deltaTime; // update elapsed time each frame;

                float progress = Mathf.Clamp01(elapsedTime / _jumpDuration); // progress goes from 0 to 1

                float easeOut = 1f - Mathf.Pow(1f - progress, 2); // see https://notes.yvt.jp/Graphics/Easing-Functions/

                Vector2 pos = startPos;
                pos.y += _jumpHeight * easeOut;

                transform.SetPositionAndRotation(pos, Quaternion.Slerp(transform.rotation, Quaternion.Euler(Vector3.forward * angle), _turnSpeed));

                yield return null;
            }

            // fall slowly using acceleration 
            while (gameObject.activeSelf)
            {
                Vector2 pos = transform.position;

                _currentFallSpeed = Mathf.MoveTowards(_currentFallSpeed, _fallSpeed, _fallAcceleration * Time.deltaTime);
                pos.y -= _currentFallSpeed;

                transform.position = pos;

                // viewport co-ordinate origin is (0,0) which is bottom left corner and top right corner is (1,1)
                // convert world position to viewport co-ordinate and then check if that value is less than 0 which is viewport bottom bound
                if (Camera.main.WorldToViewportPoint(pos).y < 0)
                {
                    gameObject.SetActive(false);
                }
                yield return null;
            }
        }
    }
}