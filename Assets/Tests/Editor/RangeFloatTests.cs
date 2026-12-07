using NUnit.Framework;
using UnityEngine;
using ZooWorld.Game;

namespace ZooWorld.Tests
{
    public class RangeFloatTests
    {
        [Test]
        public void Constructor_SetsMinAndMax()
        {
            var range = new RangeFloat(1f, 2f);
            Assert.AreEqual(1f, range.min);
            Assert.AreEqual(2f, range.max);
        }

        [Test]
        public void Random_MinEqualsMax_ReturnsThatValue()
        {
            var range = new RangeFloat(2.5f, 2.5f);
            Assert.AreEqual(2.5f, range.Random());
        }

        [Test]
        public void Random_StaysWithinBounds()
        {
            var range = new RangeFloat(1f, 2f);
            for (int seed = 0; seed < 64; seed++)
            {
                Random.InitState(seed);
                float value = range.Random();
                Assert.GreaterOrEqual(value, 1f);
                Assert.LessOrEqual(value, 2f);
            }
        }
    }
}
