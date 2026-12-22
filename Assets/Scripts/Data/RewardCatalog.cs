using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace VertigoWheel.Data
{
    [CreateAssetMenu(fileName = "RewardCatalog", menuName = "Wheel Game/Reward Catalog")]
    public class RewardCatalog : ScriptableObject
    {
        #region Serialized Fields

        [SerializeField] private List<RewardData> _rewards = new List<RewardData>();

        #endregion

        #region Public API

        public bool TryGetReward(string rewardId, out RewardData reward)
        {
            for (int rewardIndex = 0; rewardIndex < _rewards.Count; rewardIndex++)
            {
                RewardData candidate = _rewards[rewardIndex];

                if (candidate && candidate.Id == rewardId)
                {
                    reward = candidate;
                    return true;
                }
            }

            reward = null;
            return false;
        }

                public void CollectSpriteReferences(ISet<AssetReferenceSprite> references)
        {
            for (int rewardIndex = 0; rewardIndex < _rewards.Count; rewardIndex++)
            {
                RewardData reward = _rewards[rewardIndex];

                if (reward)
                {
                    reward.CollectSpriteReferences(references);
                }
            }
        }

        #endregion

        #region Editor

#if UNITY_EDITOR
        [ContextMenu("Collect All Rewards In Project")]
        private void CollectAllRewards()
        {
            _rewards.Clear();

            string[] rewardGuids = UnityEditor.AssetDatabase.FindAssets("t:RewardData");

            for (int guidIndex = 0; guidIndex < rewardGuids.Length; guidIndex++)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(rewardGuids[guidIndex]);
                RewardData reward = UnityEditor.AssetDatabase.LoadAssetAtPath<RewardData>(assetPath);

                if (reward)
                {
                    reward.AssignIdFromAsset();
                    _rewards.Add(reward);
                }
            }

            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssets();
        }

        private void OnValidate()
        {
            HashSet<string> seenIds = new HashSet<string>();

            for (int rewardIndex = 0; rewardIndex < _rewards.Count; rewardIndex++)
            {
                RewardData reward = _rewards[rewardIndex];

                if (!reward)
                {
                    continue;
                }

                if (string.IsNullOrEmpty(reward.Id))
                {
                    Debug.LogWarning($"{name}: {reward.name} has no id. Run Collect All Rewards In Project.", this);
                }
                else if (!seenIds.Add(reward.Id))
                {
                    Debug.LogWarning($"{name}: {reward.name} shares its id with another reward.", this);
                }
            }
        }
#endif

        #endregion
    }
}