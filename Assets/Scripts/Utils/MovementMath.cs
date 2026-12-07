using UnityEngine;

namespace ZooWorld.Game
{
    public static class MovementMath
    {
        public static Vector3 RandomHorizontalDirection()
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
        }

        public static Vector3 ApplyJitter(Vector3 direction, float degrees)
        {
            if (degrees <= 0f) return direction;
            return Quaternion.AngleAxis(Random.Range(-degrees, degrees), Vector3.up) * direction;
        }
    }
}
