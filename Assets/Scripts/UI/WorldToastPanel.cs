using R3;
using UnityEngine;
using VContainer;
using ZooWorld.Core;

namespace ZooWorld.Game
{
    public class WorldToastPanel : InjectedBehaviour
    {
        [SerializeField] private WorldToastItem _itemPrefab;

        [Inject] private IToastNotificationService _toastService;
        [Inject] private IPoolService _poolService;

        private readonly CompositeDisposable _disposables = new();
        private RectTransform _rectTransform;

        protected override void OnInjected()
        {
            _rectTransform = (RectTransform)transform;
            _toastService.OnNotification
                .Subscribe(ShowNotification)
                .AddTo(_disposables);
        }

        private void ShowNotification(ToastNotification notification)
        {
            var item = _poolService.Spawn(_itemPrefab, Vector3.zero, Quaternion.identity, _rectTransform);
            item.Show(notification.Text, notification.WorldPosition, _rectTransform);
        }

        private void OnDestroy()
        {
            _disposables.Dispose();
        }
    }
}
