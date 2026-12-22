using System.Collections.Generic;
using UnityEngine;

namespace VertigoWheel.Views
{
    public class WalletPanelView : MonoBehaviour
    {
        #region Serialized Fields

        [SerializeField] private RewardListView _rewardList;

        #endregion

        #region Unity Lifecycle

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_rewardList)
            {
                _rewardList = GetComponentInChildren<RewardListView>(true);
            }
        }
#endif

        #endregion

        #region Public API

        public void ShowBalances(IReadOnlyList<RewardListEntry> entries)
        {
            _rewardList.Show(entries);
        }

        #endregion
    }
}