using UnityEngine;

namespace ZooWorld.Game
{
    public static class CameraExtensions
    {
        public static bool IsInFieldOfView(this Camera camera, Vector3 position)
        {
            var viewportPoint = camera.WorldToViewportPoint(position);
            return viewportPoint.z > 0 && viewportPoint.x > 0 && viewportPoint.x < 1 && viewportPoint.y > 0 && viewportPoint.y < 1;
        }

        public static bool TryGetRandomPointOnPlane(this Camera camera, Plane plane, out Vector3 point)
        {
            var ray = camera.ViewportPointToRay(new Vector3(Random.value, Random.value, 0f));
            if (plane.Raycast(ray, out var distance))
            {
                point = ray.GetPoint(distance);
                return true;
            }

            point = default;
            return false;
        }
    }
}
