using System;
using UnityEngine;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    [Serializable]
    public class JumpMovement : MovementStrategyBase
    {
        private const float GroundCheckHeight = 0.5f;
        private const float GroundCheckSkin = 0.1f;

        [SerializeField] private RangeFloat _interval = new(1, 2);
        [SerializeField] private RangeFloat _distance = new(2, 2.5f);
        [SerializeField] private float _height = 0.7f;
        [SerializeField] private float _returnJitterDegrees = 15f;
        [SerializeField] private float _rotationSpeed = 720f;

        private float _timeUntilJump;
        private bool _wasOutside;

        public override IMovementStrategy Clone()
        {
            return (JumpMovement)MemberwiseClone();
        }

        public override void FixedUpdate()
        {
            bool outside = CameraService.IsOutsideFieldOfView(Body.position);

            if (outside && !_wasOutside)
            {
                Vector3 velocity = Body.linearVelocity;
                float horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;
                Vector3 centerDirection = MovementMath.ApplyJitter(CameraService.DirectionToCenter(Body.position), _returnJitterDegrees);
                Body.linearVelocity = centerDirection * horizontalSpeed + new Vector3(0f, velocity.y, 0f);
            }

            RotateToMovement();

            _wasOutside = outside;

            _timeUntilJump -= Time.fixedDeltaTime;
            if (_timeUntilJump > 0f) return;

            if (!IsGrounded()) return;

            Vector3 direction = outside
                ? MovementMath.ApplyJitter(CameraService.DirectionToCenter(Body.position), _returnJitterDegrees)
                : MovementMath.RandomHorizontalDirection();
            Body.linearVelocity = CalculateLaunchVelocity(direction, _distance.Random(), _height, -Physics.gravity.y);
            _timeUntilJump = _interval.Random();
        }

        private bool IsGrounded()
        {
            Vector3 origin = Body.position + Vector3.up * GroundCheckHeight;
            return Physics.Raycast(origin, Vector3.down, GroundCheckHeight + GroundCheckSkin);
        }

        public static Vector3 CalculateLaunchVelocity(
            Vector3 horizontalDirection, float distance, float height, float gravity)
        {
            float verticalSpeed = Mathf.Sqrt(2f * gravity * height);
            float flightTime = 2f * verticalSpeed / gravity;
            float horizontalSpeed = distance / flightTime;

            Vector3 planar = new Vector3(horizontalDirection.x, 0f, horizontalDirection.z).normalized;
            return planar * horizontalSpeed + Vector3.up * verticalSpeed;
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
