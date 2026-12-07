using R3;
using TMPro;
using UnityEngine;
using VContainer;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    public class DeathCounterPanel : InjectedBehaviour
    {
        [SerializeField] private TMP_Text _deadPraysText;
        [SerializeField] private TMP_Text _deadPredatorsText;

        [Inject] private IStatisticsService _statistics;

        private readonly CompositeDisposable _disposables = new();

        protected override void OnInjected()
        {
            Bind(AnimalType.Prey, _deadPraysText);
            Bind(AnimalType.Predator, _deadPredatorsText);
        }

        private void Bind(AnimalType type, TMP_Text text)
        {
            _statistics.Observe(new StatisticKey(StatisticType.AnimalDeath, (int)type))
                .Subscribe(value => text.text = value.ToString("0"))
                .AddTo(_disposables);
        }

        private void OnDestroy()
        {
            _disposables.Dispose();
        }
    }
}
