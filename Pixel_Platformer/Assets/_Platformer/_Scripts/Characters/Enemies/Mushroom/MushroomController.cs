using UnityEngine;

namespace PixelPlatformer
{
    [RequireComponent(typeof(EnemyPatrol), typeof(EnemyHittable))]
    public class MushroomController : MonoBehaviour
    {
        private EnemyPatrol _patrol;
        private EnemyHittable _hitHandler;

        private void Awake()
        {
            _patrol = GetComponent<EnemyPatrol>();
            _hitHandler = GetComponent<EnemyHittable>();
        }

        private void OnEnable()
        {
            _hitHandler.OnStomp += HandleStomp;
        }

        private void OnDisable()
        {
            _hitHandler.OnStomp -= HandleStomp;
        }

        private void HandleStomp()
        {
            _patrol.StopPatrol();
        }
    }
}