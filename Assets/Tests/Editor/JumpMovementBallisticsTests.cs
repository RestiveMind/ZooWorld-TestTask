using NUnit.Framework;
using UnityEngine;
using ZooWorld.Game;

namespace ZooWorld.Tests
{
    public class JumpMovementBallisticsTests
    {
        private const float Gravity = 9.81f;
        private const float Height = 0.7f;
        private const float Distance = 2f;
        private const float Tolerance = 1e-4f;

        [Test]
        public void VerticalSpeed_ProducesRequestedApexHeight()
        {
            var velocity = JumpMovement.CalculateLaunchVelocity(Vector3.forward, Distance, Height, Gravity);

            float expectedVertical = Mathf.Sqrt(2f * Gravity * Height);
            Assert.AreEqual(expectedVertical, velocity.y, Tolerance);

            float apex = velocity.y * velocity.y / (2f * Gravity);
            Assert.AreEqual(Height, apex, Tolerance);
        }

        [Test]
        public void HorizontalSpeed_CoversRequestedDistanceOverFullFlight()
        {
            var velocity = JumpMovement.CalculateLaunchVelocity(Vector3.forward, Distance, Height, Gravity);

            float flightTime = 2f * velocity.y / Gravity;
            float horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;

            Assert.AreEqual(Distance, horizontalSpeed * flightTime, 1e-3f);
        }

        [Test]
        public void PlanarDirection_IsNormalizedAndIgnoresInputY()
        {
            var input = new Vector3(3f, 10f, 4f);
            var velocity = JumpMovement.CalculateLaunchVelocity(input, Distance, Height, Gravity);

            var actualPlanar = new Vector3(velocity.x, 0f, velocity.z).normalized;
            var expectedPlanar = new Vector3(input.x, 0f, input.z).normalized;

            Assert.AreEqual(expectedPlanar.x, actualPlanar.x, Tolerance);
            Assert.AreEqual(expectedPlanar.z, actualPlanar.z, Tolerance);
        }

        [Test]
        public void ZeroDistance_LaunchesPurelyVertical()
        {
            var velocity = JumpMovement.CalculateLaunchVelocity(Vector3.forward, 0f, Height, Gravity);

            Assert.AreEqual(0f, velocity.x, Tolerance);
            Assert.AreEqual(0f, velocity.z, Tolerance);
            Assert.Greater(velocity.y, 0f);
        }
    }
}
