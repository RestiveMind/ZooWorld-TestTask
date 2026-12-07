using System.Collections.Generic;
using R3;

namespace ZooWorld.Core
{
    public class StatisticsService : IStatisticsService
    {
        private readonly Dictionary<StatisticKey, ReactiveProperty<float>> _values = new();

        public void Increment(StatisticKey key, float value)
        {
            var property = GetOrCreate(key);
            property.Value += value;
        }

        public float Get(StatisticKey key)
        {
            return _values.TryGetValue(key, out var property) ? property.CurrentValue : 0f;
        }

        public Observable<float> Observe(StatisticKey key)
        {
            return GetOrCreate(key);
        }

        public List<KeyValuePair<StatisticKey, float>> GetCollection(StatisticType type)
        {
            var result = new List<KeyValuePair<StatisticKey, float>>();

            foreach (var pair in _values)
            {
                if (pair.Key.Type == type)
                {
                    result.Add(new KeyValuePair<StatisticKey, float>(pair.Key, pair.Value.CurrentValue));
                }
            }

            return result;
        }

        private ReactiveProperty<float> GetOrCreate(StatisticKey key)
        {
            if (!_values.TryGetValue(key, out var property))
            {
                property = new ReactiveProperty<float>(0f);
                _values.Add(key, property);
            }

            return property;
        }
    }
}
