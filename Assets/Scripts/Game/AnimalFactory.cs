using UnityEngine;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    public class AnimalFactory
    {
        private IPoolService _pool;

        public AnimalFactory(IPoolService pool)
        {
            _pool = pool;
        }

        public Animal Create(AnimalDefinition definition, Vector3 position)
        {
            if (definition.Movement == null)
            {
                Debug.LogError($"AnimalDefinition '{definition.Name}' has no movement assigned.");
                return null;
            }

            var animal = _pool.Spawn(definition.Prefab, position, Quaternion.identity);
            var movement = definition.Movement.Clone();

            animal.Construct(definition, movement);
            return animal;
        }
    }
}
