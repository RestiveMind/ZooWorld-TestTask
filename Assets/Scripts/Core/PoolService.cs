using System.Collections.Generic;
using UnityEngine;

namespace ZooWorld.Core
{
    public class PoolService : IPoolService
    {
        private readonly Dictionary<Object, IPool> _pools = new();
        private readonly Dictionary<GameObject, Object> _prefabMapping = new();

        public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Object
        {
            if (!_pools.TryGetValue(prefab, out var pool))
            {
                pool = new Pool<T>(prefab);
                _pools[prefab] = pool;
            }

            var instance = pool.Spawn(position, rotation, parent);
            var go = instance is GameObject g ? g : (instance as Component).gameObject;

            go.SetActive(true);
            _prefabMapping[go] = prefab;

            return (T)instance;
        }

        public void Despawn(Object instance)
        {
            var go = instance is GameObject g ? g : (instance as Component).gameObject;

            if (go == null || !_prefabMapping.TryGetValue(go, out var prefab))
                return;

            _prefabMapping.Remove(go);

            if (_pools.TryGetValue(prefab, out var pool))
            {
                pool.Despawn(instance);
            }
        }
    }
}