using UnityEngine;

namespace ZooWorld.Game
{
    public static class FoodChainResolver
    {
        public static CollisionOutcome Resolve(AnimalType first, AnimalType second)
        {
            if (first == AnimalType.Predator && second == AnimalType.Prey)
                return CollisionOutcome.SecondDies;

            if (first == AnimalType.Prey && second == AnimalType.Predator)
                return CollisionOutcome.FirstDies;

            if (first == AnimalType.Predator && second == AnimalType.Predator)
                return Random.value < 0.5f ? CollisionOutcome.FirstDies : CollisionOutcome.SecondDies;

            return CollisionOutcome.None;
        }
    }
}
