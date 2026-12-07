using UnityEngine;

namespace ZooWorld.Core
{
    public interface IPoolService
    {
        T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Object;
        void Despawn(Object instance);
    }
}
