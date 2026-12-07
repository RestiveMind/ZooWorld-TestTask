using System.Collections.Generic;
using UnityEngine;

namespace ZooWorld.Core
{
    public class Pool<T> : IPool where T : Object
    {
        private readonly T _prefab;
        private readonly Stack<T> _inactive = new();

        public Pool(T prefab)
        {
            _prefab = prefab;
        }

        public Object Spawn(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            T instance = null;

            if (_inactive.Count > 0)
            {
                instance = _inactive.Pop();
            }

            if (instance == null)
            {
                instance = Object.Instantiate(_prefab, position, rotation, parent);
                return instance;
            }

            if (instance is GameObject go)
            {
                var t = go.transform;
                if (parent != null) t.SetParent(parent);
                t.SetPositionAndRotation(position, rotation);
            }
            else if (instance is Component comp)
            {
                var t = comp.transform;
                if (parent != null) t.SetParent(parent);
                t.SetPositionAndRotation(position, rotation);
            }

            return instance;
        }

        public void Despawn(Object instance)
        {
            var typed = ResolveInstance(instance);
            if (typed != null)
            {
                if (typed is GameObject go)
                    go.SetActive(false);
                else if (typed is Component comp)
                    comp.gameObject.SetActive(false);

                _inactive.Push(typed);
            }
        }

        private T ResolveInstance(Object instance)
        {
            if (instance is T typed)
                return typed;

            if (instance is GameObject go && typeof(Component).IsAssignableFrom(typeof(T)))
                return go.GetComponent<T>();

            return null;
        }

        public void Clear()
        {
            while (_inactive.Count > 0)
            {
                var obj = _inactive.Pop();
                if (obj != null)
                {
                    Object.Destroy(obj is Component comp ? comp.gameObject : obj);
                }
            }
        }
    }
}
