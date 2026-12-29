using System.Collections;
using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(Animator), typeof(Collider2D), typeof(SpriteRenderer))]
    public class TurtleController : MonoBehaviour, IHittable
    {
        private const float NORMAL_THRESHOLD = 0.5f;

        private static readonly int SpikeInID = Animator.StringToHash("spikeIn");
        private static readonly int SpikeOutID = Animator.StringToHash("spikeOut");
        private static readonly int HitID = Animator.StringToHash("hit");

        [SerializeField] private float _idleWaitTime = 3f;
        [SerializeField] private AudioClip _stompAudioClip;

        [SerializeField] private float _turnAngle = 15f;
        [SerializeField] private float _jumpHeight = 0.8f;
        [SerializeField] private float _jumpDuration = 0.6f;
        [SerializeField] private float _turnSpeed = 0.2f;
        [SerializeField] private float _fallAcceleration = 1f;
        [SerializeField] private float _fallSpeed = 0.5f;


        private float _currentFallSpeed;
        private float _bounceForce = 20f;


        private SpriteRenderer _renderer;

        private Collider2D _collider;
        private Animator _animator;
        private WaitForSeconds _idleDuration;
        private bool _isSpikeOut = true;
        private bool _isAlive = true;
        private bool _isHittable = true;

        public bool IsHittable { get { return _isHittable; } }

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _collider = GetComponent<Collider2D>();
            _renderer = GetComponent<SpriteRenderer>();

            _idleDuration = new WaitForSeconds(_idleWaitTime);
        }

        private void Start()
        {
            StartCoroutine(SpikeRoutine());
        }

        private IEnumerator SpikeRoutine()
        {
            while (_isAlive)
            {
                yield return _idleDuration;

                _animator.SetTrigger(SpikeInID);
                _isSpikeOut = false;

                yield return _idleDuration;

                _animator.SetTrigger(SpikeOutID);
                _isSpikeOut = true;
            }
        }

        public void TakeHit(Transform source)
        {
            if (!_isHittable || source == null) return;

            // direction from this enemy towards whoever touched it
            Vector2 direction = (source.position - transform.position).normalized;

            bool hitFromAbove = direction.y > NORMAL_THRESHOLD;

            if (hitFromAbove && !_isSpikeOut)
            {
                // stomp this enemy
                _isHittable = false;
                _isAlive = false;
                GameEvents.Publish(new StompedEnemyEventData());
                GameEvents.Publish(new CameraShakeEventData());

                if (_stompAudioClip != null)
                    AudioManager.Instance.PlaySFX(_stompAudioClip);

                HandleStomp();

                // bounce the source off our head
                if (source.TryGetComponent(out IBouncable bouncable))
                    bouncable.Bounce(_bounceForce);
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

            _animator.SetTrigger(HitID);

            StartCoroutine(HitRoutine());
        }

        private IEnumerator HitRoutine()
        {
            Vector2 startPos = transform.position;
            float angle = Random.Range(-_turnAngle, _turnAngle);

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