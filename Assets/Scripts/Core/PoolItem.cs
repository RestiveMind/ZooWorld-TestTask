using VContainer;

namespace ZooWorld.Core
{
    public class PoolItem : InjectedBehaviour
    {
        [Inject] private IPoolService _poolService;

        protected virtual void OnDisable()
        {
            _poolService?.Despawn(gameObject);
        }
    }
}
