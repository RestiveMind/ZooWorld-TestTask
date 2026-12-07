using System;

namespace ZooWorld.Game
{
    [Serializable]
    public struct RangeFloat
    {
        public float min;
        public float max;

        public RangeFloat(float min, float max)
        {
            this.min = min;
            this.max = max;
        }

        public float Random()
        {
            if (min == max) return min;
            return UnityEngine.Random.Range(min, max);
        }
    }
}
