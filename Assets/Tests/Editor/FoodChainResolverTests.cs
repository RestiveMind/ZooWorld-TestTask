using NUnit.Framework;
using UnityEngine;
using ZooWorld.Game;

namespace ZooWorld.Tests
{
    public class FoodChainResolverTests
    {
        [Test]
        public void PreyVsPrey_ReturnsNone()
        {
            Assert.AreEqual(CollisionOutcome.None, FoodChainResolver.Resolve(AnimalType.Prey, AnimalType.Prey));
        }

        [Test]
        public void PredatorVsPrey_SecondDies()
        {
            Assert.AreEqual(CollisionOutcome.SecondDies, FoodChainResolver.Resolve(AnimalType.Predator, AnimalType.Prey));
        }

        [Test]
        public void PreyVsPredator_FirstDies()
        {
            Assert.AreEqual(CollisionOutcome.FirstDies, FoodChainResolver.Resolve(AnimalType.Prey, AnimalType.Predator));
        }

        [Test]
        public void PredatorVsPredator_ExactlyOneDies()
        {
            var outcome = FoodChainResolver.Resolve(AnimalType.Predator, AnimalType.Predator);
            Assert.That(outcome, Is.EqualTo(CollisionOutcome.FirstDies).Or.EqualTo(CollisionOutcome.SecondDies));
        }

        [Test]
        public void PredatorVsPredator_BothOutcomesReachable()
        {
            bool firstDies = false;
            bool secondDies = false;

            for (int seed = 0; seed < 64; seed++)
            {
                Random.InitState(seed);
                var outcome = FoodChainResolver.Resolve(AnimalType.Predator, AnimalType.Predator);
                firstDies |= outcome == CollisionOutcome.FirstDies;
                secondDies |= outcome == CollisionOutcome.SecondDies;
            }

            Assert.IsTrue(firstDies, "FirstDies branch never produced across fixed seeds.");
            Assert.IsTrue(secondDies, "SecondDies branch never produced across fixed seeds.");
        }
    }
}
