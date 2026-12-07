using NUnit.Framework;
using UnityEngine;
using ZooWorld.Game;

namespace ZooWorld.Tests
{
    public class MovementMathTests
    {
        [Test]
        public void RandomHorizontalDirection_IsUnitAndHorizontal()
        {
            for (int seed = 0; seed < 32; seed++)
            {
                Random.InitState(seed);
                var direction = MovementMath.RandomHorizontalDirection();

                Assert.AreEqual(0f, direction.y, 1e-6f);
                Assert.AreEqual(1f, direction.magnitude, 1e-4f);
            }
        }

        [Test]
        public void ApplyJitter_ZeroDegrees_ReturnsOriginal()
        {
            Assert.AreEqual(Vector3.forward, MovementMath.ApplyJitter(Vector3.forward, 0f));
        }

        [Test]
        public void ApplyJitter_NegativeDegrees_ReturnsOriginal()
        {
            Assert.AreEqual(Vector3.right, MovementMath.ApplyJitter(Vector3.right, -5f));
        }

        [Test]
        public void ApplyJitter_StaysWithinAngleAndPreservesMagnitude()
        {
            var direction = Vector3.forward;
            for (int seed = 0; seed < 32; seed++)
            {
                Random.InitState(seed);
                var jittered = MovementMath.ApplyJitter(direction, 15f);

                Assert.AreEqual(direction.magnitude, jittered.magnitude, 1e-4f);
                Assert.LessOrEqual(Vector3.Angle(direction, jittered), 15f + 1e-3f);
            }
        }
    }
}
