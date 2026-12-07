using System;
using UnityEngine;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    [Serializable]
    public class LinearMovement : MovementStrategyBase
    {
        [SerializeField] private float _speed = 1.5f;
        [SerializeField] private float _returnJitterDegrees = 15f;
        [SerializeField] private float _rotationSpeed = 720f;

        private Vector3 _direction;
        private bool _wasOutside;

        public override IMovementStrategy Clone()
        {
            return (LinearMovement)MemberwiseClone();
        }

        public override void Initialize(Rigidbody body, ICameraService camera)
        {
            base.Initialize(body, camera);
            _direction = MovementMath.RandomHorizontalDirection();
        }

        public override void FixedUpdate()
        {
            bool outside = CameraService.IsOutsideFieldOfView(Body.position);

            if (outside && !_wasOutside)
            {
                _direction = MovementMath.ApplyJitter(CameraService.DirectionToCenter(Body.position), _returnJitterDegrees);
            }

            _wasOutside = outside;

            Vector3 velocity = Body.linearVelocity;
            Body.linearVelocity = _direction * _speed + new Vector3(0f, velocity.y, 0f);

            RotateToMovement();
        }

        private void RotateToMovement()
        {
            Vector3 direction = Body.linearVelocity;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;

            var targetRotation = Quaternion.LookRotation(direction);
            Body.MoveRotation(Quaternion.RotateTowards(Body.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime));
        }
    }
}
