using TMPro;
using UnityEngine;

namespace ZooWorld.Game
{
    public class WorldToastItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private float _duration = 1.5f;
        [SerializeField] private float _fadeDuration = 0.25f;
        [SerializeField] private Vector2 _screenOffset = new(0f, -30f);
        [SerializeField] private float _driftDistance = 20f;

        private RectTransform _rectTransform;
        private RectTransform _panelRect;
        private Vector3 _worldPosition;
        private float _elapsed;

        private void Awake()
        {
            _rectTransform = (RectTransform)transform;
        }

        public void Show(string text, Vector3 worldPosition, RectTransform panelRect)
        {
            _text.text = text;
            _worldPosition = worldPosition;
            _panelRect = panelRect;
            _elapsed = 0f;
            _canvasGroup.alpha = 0f;

            UpdatePosition();
        }

        private void LateUpdate()
        {
            _elapsed += Time.deltaTime;

            if (_elapsed >= _duration)
            {
                gameObject.SetActive(false);
                return;
            }

            UpdatePosition();

            var fadeIn = Mathf.Clamp01(_elapsed / _fadeDuration);
            var fadeOut = Mathf.Clamp01((_duration - _elapsed) / _fadeDuration);
            _canvasGroup.alpha = Mathf.Min(fadeIn, fadeOut);
        }

        private void UpdatePosition()
        {
            var screenPoint = Camera.main.WorldToScreenPoint(_worldPosition);
            if (screenPoint.z <= 0f)
            {
                _canvasGroup.alpha = 0f;
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(_panelRect, screenPoint, null, out var localPoint);
            var drift = _driftDistance * (_elapsed / _duration);
            _rectTransform.anchoredPosition = localPoint + _screenOffset - new Vector2(0f, drift);
        }
    }
}
