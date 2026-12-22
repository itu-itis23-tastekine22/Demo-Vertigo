using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using VertigoWheel.Events;

namespace VertigoWheel.Views
{
    public class BombPopupView : MonoBehaviour
    {
        #region Serialized Fields

        [Header("UI Elements")]
        [SerializeField, FormerlySerializedAs("giveUpButton")] private Button _giveUpButton;
        [SerializeField, FormerlySerializedAs("popupRoot")] private RectTransform _popupRoot;

        [Header("Animation Settings")]
        [SerializeField, FormerlySerializedAs("showDuration"), Min(0f)] private float _showDuration = 0.3f;

        #endregion

        #region Fields

        private IEventBus _eventBus;
        private Tween _showTween;

        #endregion

        #region Unity Lifecycle

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_giveUpButton)
            {
                _giveUpButton = GetComponentInChildren<Button>(true);
            }
        }
#endif

        private void OnEnable()
        {
            _giveUpButton.onClick.AddListener(HandleGiveUpButtonClicked);
        }

        private void OnDisable()
        {
            _giveUpButton.onClick.RemoveListener(HandleGiveUpButtonClicked);
        }

        private void OnDestroy()
        {
            KillShowTween();
        }

        #endregion

        #region Public API

        public void Initialize(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public void Show()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            KillShowTween();

            _popupRoot.localScale = Vector3.zero;
            _showTween = _popupRoot
                .DOScale(1f, _showDuration)
                .SetEase(Ease.OutBack)
                .SetLink(gameObject);
        }

        public void Hide()
        {
            KillShowTween();
            gameObject.SetActive(false);
        }

        #endregion

        #region Handlers

        private void HandleGiveUpButtonClicked()
        {
            _eventBus.Publish(new GiveUpRequestedEvent());
        }

        #endregion

        #region Helpers

        private void KillShowTween()
        {
            if (_showTween != null)
            {
                _showTween.Kill();
                _showTween = null;
            }
        }

        #endregion
    }
}