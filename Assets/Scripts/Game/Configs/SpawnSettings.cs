using UnityEngine;

namespace ZooWorld.Game
{
    public class SpawnSettings : ScriptableObject
    {
        [SerializeField] private RangeFloat _spawnInterval;
        [SerializeField] private AnimalDefinition[] _entities;

        public RangeFloat SpawnInterval => _spawnInterval;
        public AnimalDefinition RandomEntity => _entities.Random();
    }
}
