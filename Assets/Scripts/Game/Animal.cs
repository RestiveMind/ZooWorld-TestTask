using UnityEngine;
using VContainer;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    public class Animal : InjectedBehaviour
    {
        [SerializeField] private Rigidbody _targetRigidbody;

        [Inject] private IStatisticsService _statistics;
        [Inject] private IToastNotificationService _toast;
        [Inject] private ICameraService _camera;

        private AnimalDefinition _definition;
        private IMovementStrategy _movement;
        private Rigidbody _body;

        public bool IsAlive { get; private set; }

        public void Construct(AnimalDefinition definition, IMovementStrategy movement)
        {
            _definition = definition;
            _movement = movement;
            IsAlive = true;

            _body = _targetRigidbody == null ?  GetComponent<Rigidbody>() : _targetRigidbody;

            foreach (var body in GetComponentsInChildren<Rigidbody>())
            {
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }

                if (!body.TryGetComponent<AnimalCollisionProxy>(out var proxy))
                {
                    proxy = body.gameObject.AddComponent<AnimalCollisionProxy>();
                }
                
                proxy.Initialize(this);
            }

            IgnoreSelfCollisions();

            movement.Initialize(_body, _camera);
        }

        public void HandleCollision(Collision collision)
        {
            if (!IsAlive) return;

            var other = collision.collider.GetComponentInParent<Animal>();
            if (other == null || other == this || !other.IsAlive) return;

            if (GetEntityId() < other.GetEntityId()) return;

            var outcome = FoodChainResolver.Resolve(_definition.Type, other._definition.Type);

            if (outcome == CollisionOutcome.FirstDies)
            {
                Die();
                other.ShowEatNotification();
            }
            else if (outcome == CollisionOutcome.SecondDies)
            {
                other.Die();
                ShowEatNotification();
            }
        }

        private void ShowEatNotification()
        {
            _toast.Show("Tasty!", _body.position);
        }

        public void Die()
        {
            if (!IsAlive) return;

            IsAlive = false;
            _statistics.Increment(new StatisticKey(StatisticType.AnimalDeath, (int)_definition.Type), 1f);
            gameObject.SetActive(false);
        }

        private void IgnoreSelfCollisions()
        {
            var colliders = GetComponentsInChildren<Collider>();
            for (int i = 0; i < colliders.Length; i++)
            for (int j = i + 1; j < colliders.Length; j++)
                Physics.IgnoreCollision(colliders[i], colliders[j]);
        }

        private void FixedUpdate()
        {
            if (_movement == null) return;

            _movement.FixedUpdate();
        }
    }
}
