using UnityEngine;

namespace ZooWorld.Core
{
    public interface IPool
    {
        Object Spawn(Vector3 position, Quaternion rotation, Transform parent = null);
        void Despawn(Object instance);
        void Clear();
    }
}