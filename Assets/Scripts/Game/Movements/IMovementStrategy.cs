using UnityEngine;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    public interface IMovementStrategy
    {
        IMovementStrategy Clone();
        void Initialize(Rigidbody body, ICameraService camera);
        void FixedUpdate();
    }
}
