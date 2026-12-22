using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace VertigoWheel.Views
{
    public class RewardListView : MonoBehaviour
    {
        #region Serialized Fields

        [SerializeField] private RectTransform _content;
        [SerializeField] private RewardItemView _itemPrefab;

        #endregion

        #region Fields

        private readonly List<RewardItemView> _activeItems = new List<RewardItemView>();
        private ObjectPool<RewardItemView> _itemPool;

        #endregion

        #region Unity Lifecycle

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_content)
            {
                _content = (RectTransform)transform;
            }
        }
#endif

        private void Awake()
        {
            _itemPool = new ObjectPool<RewardItemView>(CreateItem, HandleItemTaken, HandleItemReleased, HandleItemDestroyed);
        }

        #endregion

        #region Public API

        public void Show(IReadOnlyList<RewardListEntry> entries)
        {
            ReleaseActiveItems();

            for (int entryIndex = 0; entryIndex < entries.Count; entryIndex++)
            {
                RewardListEntry entry = entries[entryIndex];
                RewardItemView item = _itemPool.Get();
                item.Show(entry.Icon, entry.Amount);
                _activeItems.Add(item);
            }
        }

        #endregion

        #region Helpers

        private void ReleaseActiveItems()
        {
            for (int itemIndex = 0; itemIndex < _activeItems.Count; itemIndex++)
            {
                _itemPool.Release(_activeItems[itemIndex]);
            }

            _activeItems.Clear();
        }

        #endregion

        #region Pool Callbacks

        private RewardItemView CreateItem()
        {
            return Instantiate(_itemPrefab, _content);
        }

        private void HandleItemTaken(RewardItemView item)
        {
            item.gameObject.SetActive(true);
            item.transform.SetAsLastSibling();
        }

        private void HandleItemReleased(RewardItemView item)
        {
            item.gameObject.SetActive(false);
        }

        private void HandleItemDestroyed(RewardItemView item)
        {
            Destroy(item.gameObject);
        }

        #endregion
    }
}