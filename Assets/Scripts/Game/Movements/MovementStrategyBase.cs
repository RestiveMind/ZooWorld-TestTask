using System;
using UnityEngine;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    [Serializable]
    public abstract class MovementStrategyBase : IMovementStrategy
    {
        protected Rigidbody Body { get; private set; }
        protected ICameraService CameraService { get; private set; }

        public virtual void Initialize(Rigidbody body, ICameraService camera)
        {
            Body = body;
            CameraService = camera;
        }

        public abstract IMovementStrategy Clone();

        public abstract void FixedUpdate();
    }
}
