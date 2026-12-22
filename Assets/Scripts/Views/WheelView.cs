using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using VertigoWheel.Core;
using VertigoWheel.Data;
using VertigoWheel.Events;

namespace VertigoWheel.Views
{
    public class WheelView : MonoBehaviour
    {
        #region Constants

        private const float FULL_CIRCLE_DEGREES = 360f;

        #endregion

        #region Serialized Fields

        [Header("Visual Elements")]
        [SerializeField, FormerlySerializedAs("wheelBaseImage")] private Image _baseImage;
        [SerializeField, FormerlySerializedAs("wheelIndicatorImage")] private Image _indicatorImage;
        [SerializeField, FormerlySerializedAs("wheelRotator")] private RectTransform _rotator;
        [SerializeField, FormerlySerializedAs("spinButton")] private Button _spinButton;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _subtitleText;

        [Header("Slices")]
        [SerializeField, FormerlySerializedAs("slices")] private WheelSliceView[] _sliceViews;

        [Header("Spin Settings")]
        [SerializeField, FormerlySerializedAs("spinDuration"), Min(0.1f)] private float _spinDuration = 4f;
        [SerializeField, FormerlySerializedAs("fullRotations"), Range(1, 15)] private int _fullRotations = 5;
        [SerializeField, FormerlySerializedAs("spinEase")] private Ease _spinEase = Ease.OutQuart;

        #endregion

        #region Fields

        private IEventBus _eventBus;
        private Tween _spinTween;

        #endregion

        #region Unity Lifecycle

#if UNITY_EDITOR
        private void OnValidate()
        {
            _sliceViews = GetComponentsInChildren<WheelSliceView>(true);

            if (!_spinButton)
            {
                _spinButton = GetComponentInChildren<Button>(true);
            }
        }
#endif

        private void OnEnable()
        {
            _spinButton.onClick.AddListener(HandleSpinButtonClicked);
        }

        private void OnDisable()
        {
            _spinButton.onClick.RemoveListener(HandleSpinButtonClicked);
        }

        private void OnDestroy()
        {
            KillSpinTween();
        }

        #endregion

        #region Public API

        public void Initialize(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public void ShowWheel(RuntimeWheel wheel)
        {
            ShowHeader(wheel.ZoneType);

            _baseImage.sprite = wheel.Config.BaseSprite;
            _indicatorImage.sprite = wheel.Config.IndicatorSprite;

            int visibleSliceCount = Mathf.Min(_sliceViews.Length, wheel.Slices.Count);

            for (int sliceIndex = 0; sliceIndex < visibleSliceCount; sliceIndex++)
            {
                ISliceOutcome slice = wheel.Slices[sliceIndex];
                _sliceViews[sliceIndex].Show(slice.Icon, slice.Amount);
            }
        }

        public void PlaySpin(int targetSliceIndex)
        {
            float sliceAngle = FULL_CIRCLE_DEGREES / _sliceViews.Length;
            float targetAngle = targetSliceIndex * sliceAngle;
            float totalRotation = _fullRotations * FULL_CIRCLE_DEGREES - targetAngle;

            KillSpinTween();

            _spinTween = _rotator
                .DOLocalRotate(new Vector3(0f, 0f, -totalRotation), _spinDuration, RotateMode.FastBeyond360)
                .SetEase(_spinEase)
                .SetLink(gameObject)
                .OnComplete(HandleSpinTweenCompleted);
        }

        public void SetSpinInteractable(bool isInteractable)
        {
            _spinButton.interactable = isInteractable;
        }

        #endregion

        #region Handlers

        private void HandleSpinButtonClicked()
        {
            _eventBus.Publish(new SpinRequestedEvent());
        }

        private void HandleSpinTweenCompleted()
        {
            _spinTween = null;
            _eventBus.Publish(new SpinAnimationCompletedEvent());
        }

        #endregion

        #region Helpers

        private void ShowHeader(ZoneTypeData zoneType)
        {
            _titleText.text = zoneType.WheelTitle;
            _titleText.color = zoneType.TitleColor;
            _subtitleText.text = zoneType.WheelSubtitle;
            _subtitleText.color = zoneType.TitleColor;
        }

        private void KillSpinTween()
        {
            if (_spinTween != null)
            {
                _spinTween.Kill();
                _spinTween = null;
            }
        }

        #endregion
    }
}