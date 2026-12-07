using UnityEngine;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    public sealed class CameraService : ICameraService
    {
        public bool IsOutsideFieldOfView(Vector3 worldPosition)
        {
            var camera = Camera.main;
            return camera != null && !camera.IsInFieldOfView(worldPosition);
        }

        public Vector3 DirectionToCenter(Vector3 worldPosition)
        {
            var center = Vector3.zero;
            var camera = Camera.main;
            if (camera != null)
            {
                var groundPlane = new Plane(Vector3.up, Vector3.zero);
                var ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                if (groundPlane.Raycast(ray, out var distance))
                    center = ray.GetPoint(distance);
            }

            var toCenter = center - worldPosition;
            toCenter.y = 0f;
            return toCenter.normalized;
        }

        public bool TryGetRandomPointOnPlane(Plane plane, out Vector3 point)
        {
            var camera = Camera.main;
            if (camera == null)
            {
                point = default;
                return false;
            }

            return camera.TryGetRandomPointOnPlane(plane, out point);
        }
    }
}
