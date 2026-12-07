using System.Collections.Generic;
using R3;

namespace ZooWorld.Core
{
    public interface IStatisticsService
    {
        void Increment(StatisticKey key, float value);
        float Get(StatisticKey key);
        Observable<float> Observe(StatisticKey key);
        List<KeyValuePair<StatisticKey, float>> GetCollection(StatisticType type);
    }
}
