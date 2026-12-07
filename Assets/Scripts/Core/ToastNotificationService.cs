using R3;
using UnityEngine;

namespace ZooWorld.Core
{
    public struct ToastNotification
    {
        public string Text;
        public Vector3 WorldPosition;
    }

    public class ToastNotificationService : IToastNotificationService
    {
        private readonly Subject<ToastNotification> _subject = new();
        public Observable<ToastNotification> OnNotification => _subject;

        public void Show(string text, Vector3 worldPosition)
        {
            _subject.OnNext(new ToastNotification
            {
                Text = text,
                WorldPosition = worldPosition
            });
        }
    }
}
