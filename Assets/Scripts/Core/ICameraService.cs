using UnityEngine;

namespace ZooWorld.Core
{
    public interface ICameraService
    {
        bool IsOutsideFieldOfView(Vector3 worldPosition);
        Vector3 DirectionToCenter(Vector3 worldPosition);
        bool TryGetRandomPointOnPlane(Plane plane, out Vector3 point);
    }
}
