using R3;
using UnityEngine;

namespace ZooWorld.Core
{
    public interface IToastNotificationService
    {
        void Show(string text, Vector3 worldPosition);
        Observable<ToastNotification> OnNotification { get; }
    }
}
