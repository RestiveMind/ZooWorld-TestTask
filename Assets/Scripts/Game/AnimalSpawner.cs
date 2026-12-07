using UnityEngine;
using VContainer.Unity;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    public class AnimalSpawner : IFixedTickable
    {
        private SpawnSettings _settings;
        private AnimalFactory _animalFactory;
        private ICameraService _camera;

        private float _spawnTimer;

        public AnimalSpawner(SpawnSettings spawnSettings, AnimalFactory animalFactory, ICameraService camera)
        {
            _settings = spawnSettings;
            _animalFactory = animalFactory;
            _camera = camera;
            _spawnTimer = _settings.SpawnInterval.Random();
        }

        public void FixedTick()
        {
            _spawnTimer -= Time.fixedDeltaTime;
            if (_spawnTimer > 0) return;

            _spawnTimer = _settings.SpawnInterval.Random();

            var entityDefinition = _settings.RandomEntity;
            var groundPlane = new Plane(Vector3.up, Vector3.zero);
            if (!_camera.TryGetRandomPointOnPlane(groundPlane, out var spawnPos)) return;
            _animalFactory.Create(entityDefinition, spawnPos);
        }
    }
}
