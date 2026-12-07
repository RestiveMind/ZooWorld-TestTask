using UnityEngine;
using VContainer;
using VContainer.Unity;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private SpawnSettings _spawnSettings;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_spawnSettings);

            builder.Register<AnimalFactory>(Lifetime.Singleton);
            builder.Register<IPoolService, PoolService>(Lifetime.Singleton);
            builder.Register<IStatisticsService, StatisticsService>(Lifetime.Singleton);
            builder.Register<IToastNotificationService, ToastNotificationService>(Lifetime.Singleton);
            builder.Register<ICameraService, CameraService>(Lifetime.Singleton);

            builder.RegisterEntryPoint<AnimalSpawner>();
        }
    }
}

