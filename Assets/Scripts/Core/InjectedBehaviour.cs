using System;
using UnityEngine;
using VContainer.Unity;

namespace ZooWorld.Core
{
    public abstract class InjectedBehaviour : MonoBehaviour
    {
        protected virtual void Awake()
        {
            var scope = LifetimeScope.Find<LifetimeScope>(gameObject.scene);

            if (scope == null || scope.Container == null)
            {
                throw new InvalidOperationException($"{name}: LifetimeScope is missing or not built yet");
            }

            scope.Container.Inject(this);
            OnInjected();
        }

        protected virtual void OnInjected() { }
    }
}

