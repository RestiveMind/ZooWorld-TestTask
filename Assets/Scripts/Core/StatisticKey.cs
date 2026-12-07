using System;

namespace ZooWorld.Core
{
    public enum StatisticType
    {
        AnimalDeath
    }

    public readonly struct StatisticKey : IEquatable<StatisticKey>
    {
        public readonly StatisticType Type;
        public readonly int Key;

        public StatisticKey(StatisticType type, int key = 0)
        {
            Type = type;
            Key = key;
        }

        public bool Equals(StatisticKey other)
        {
            return Type == other.Type && Key == other.Key;
        }

        public override bool Equals(object obj)
        {
            return obj is StatisticKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return ((int)Type * 397) ^ Key;
            }
        }

        public override string ToString()
        {
            return Key == 0 ? Type.ToString() : $"{Type}/{Key}";
        }
    }
}
