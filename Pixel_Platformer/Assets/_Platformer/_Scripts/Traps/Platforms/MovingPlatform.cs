using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public abstract class MovingPlatform : MonoBehaviour
    {
        private const float TOP_CONTACT_THRESHOLD = 0.5f;

        protected Rigidbody2D _rb;
        protected IRideable _rider;

        protected virtual void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        #region Movement

        /// <summary>
        /// Moves the platform one step towards endPoint and carries the rider along.
        /// Returns true when the end point is reached.
        /// </summary>
        protected bool Move(Vector2 endPoint, float speed)
        {
            Vector2 next = Vector2.MoveTowards(_rb.position, endPoint, speed * Time.fixedDeltaTime);

            SetPosition(next);

            // compare with next, transform.position is not updated until physics syncs
            return next == endPoint;
        }

        /// <summary>
        /// Places the platform at the position and carries the rider by the same amount.
        /// </summary>
        protected void SetPosition(Vector2 next)
        {
            Vector2 delta = next - _rb.position;

            _rb.position = next;

            _rider?.Ride(delta);
        }

        #endregion

        #region Rider Handling

        private void OnCollisionEnter2D(Collision2D col)
        {
            if (!col.transform.TryGetComponent(out IRideable rider)) return;

            for (int i = 0; i < col.contactCount; i++)
            {
                if (-col.GetContact(i).normal.y > TOP_CONTACT_THRESHOLD)
                {
                    _rider = rider;
                    return;
                }
            }
        }

        private void OnCollisionExit2D(Collision2D col)
        {
            if (col.transform.TryGetComponent(out IRideable rider) && rider == _rider)
                _rider = null;
        }

        #endregion
    }
}