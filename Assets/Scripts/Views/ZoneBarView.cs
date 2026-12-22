using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Serialization;
using UnityEngine.UI;
using VertigoWheel.Data;

namespace VertigoWheel.Views
{
    public class ZoneBarView : MonoBehaviour
    {
        #region Constants

        private const int FIRST_ZONE = 1;
        private const float CENTER_RATIO = 0.5f;

        #endregion

        #region Serialized Fields

        [Header("Containers")]
        [SerializeField, FormerlySerializedAs("viewport")] private RectTransform _viewport;
        [SerializeField, FormerlySerializedAs("content")] private RectTransform _content;

        [Header("Prefab & Layout")]
        [SerializeField, FormerlySerializedAs("itemPrefab")] private ZoneItemView _itemPrefab;
        [SerializeField, FormerlySerializedAs("layoutGroup")] private HorizontalLayoutGroup _layoutGroup;

        [Header("Highlight")]
        [SerializeField, FormerlySerializedAs("currentZoneSprite")] private Sprite _currentZoneSprite;

        [Header("Visible Window")]
        [Tooltip("Zones shown before the current zone. Items outside the window are returned to the pool.")]
        [SerializeField, Min(0)] private int _zonesBehind = 10;
        [SerializeField, FormerlySerializedAs("zonesAhead"), Min(1)] private int _zonesAhead = 10;

        [Header("Scroll")]
        [SerializeField, FormerlySerializedAs("scrollDuration"), Min(0f)] private float _scrollDuration = 0.3f;

        #endregion

        #region Fields

        private readonly List<ZoneItemView> _activeItems = new List<ZoneItemView>();
        private ObjectPool<ZoneItemView> _itemPool;
        private ZoneSettings _zoneSettings;
        private int _firstVisibleZone = FIRST_ZONE;
        private Tween _scrollTween;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            _itemPool = new ObjectPool<ZoneItemView>(CreateItem, HandleItemTaken, HandleItemReleased, HandleItemDestroyed);
        }

        private void OnDestroy()
        {
            KillScrollTween();
        }

        #endregion

        #region Public API

        public void Initialize(ZoneSettings zoneSettings)
        {
            _zoneSettings = zoneSettings;
        }

        public void SetCurrentZone(int zone)
        {
            int firstVisibleZone = Mathf.Max(FIRST_ZONE, zone - _zonesBehind);
            float itemStep = GetItemStep();

            KillScrollTween();
            ShiftContent((firstVisibleZone - _firstVisibleZone) * itemStep);

            _firstVisibleZone = firstVisibleZone;
            RebuildItems(zone);
            ScrollToZone(zone, itemStep);
        }

        #endregion

        #region Helpers

        private void RebuildItems(int currentZone)
        {
            ReleaseActiveItems();

            int lastVisibleZone = currentZone + _zonesAhead;

            for (int zoneNumber = _firstVisibleZone; zoneNumber <= lastVisibleZone; zoneNumber++)
            {
                ZoneItemView item = _itemPool.Get();
                Sprite background = GetBackground(zoneNumber, currentZone);
                item.Setup(zoneNumber, background);
                _activeItems.Add(item);
            }
        }

        private void ReleaseActiveItems()
        {
            for (int itemIndex = 0; itemIndex < _activeItems.Count; itemIndex++)
            {
                _itemPool.Release(_activeItems[itemIndex]);
            }

            _activeItems.Clear();
        }

        private Sprite GetBackground(int zoneNumber, int currentZone)
        {
            if (zoneNumber == currentZone)
            {
                return _currentZoneSprite;
            }

            return _zoneSettings.GetZoneType(zoneNumber).ZoneBarSprite;
        }

        // Keeps the items visually in place when the window moves, so only the scroll tween is visible.
        private void ShiftContent(float offset)
        {
            Vector2 contentPosition = _content.anchoredPosition;
            contentPosition.x += offset;
            _content.anchoredPosition = contentPosition;
        }

        private void ScrollToZone(int zone, float itemStep)
        {
            int currentItemIndex = zone - _firstVisibleZone;
            float itemCenter = _layoutGroup.padding.left + currentItemIndex * itemStep + GetItemWidth() * CENTER_RATIO;
            float targetX = _viewport.rect.width * CENTER_RATIO - itemCenter;

            _scrollTween = _content
                .DOAnchorPosX(targetX, _scrollDuration)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject);
        }

        private float GetItemWidth()
        {
            return ((RectTransform)_itemPrefab.transform).rect.width;
        }

        private float GetItemStep()
        {
            return GetItemWidth() + _layoutGroup.spacing;
        }

        private void KillScrollTween()
        {
            if (_scrollTween != null)
            {
                _scrollTween.Kill();
                _scrollTween = null;
            }
        }

        #endregion

        #region Pool Callbacks

        private ZoneItemView CreateItem()
        {
            return Instantiate(_itemPrefab, _content);
        }

        private void HandleItemTaken(ZoneItemView item)
        {
            item.gameObject.SetActive(true);
            item.transform.SetAsLastSibling();
        }

        private void HandleItemReleased(ZoneItemView item)
        {
            item.gameObject.SetActive(false);
        }

        private void HandleItemDestroyed(ZoneItemView item)
        {
            Destroy(item.gameObject);
        }

        #endregion
    }
}