using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;

namespace VertigoWheel.Data
{
    [CreateAssetMenu(fileName = "Reward_New", menuName = "Wheel Game/Reward Data")]
    public class RewardData : ScriptableObject
    {
        #region Serialized Fields

        [Header("Identity")]
        [Tooltip("Stable save id taken from the asset GUID. Renaming or moving the asset does not change it.")]
        [SerializeField] private string _id;

        [Header("Definition")]
        [SerializeField, FormerlySerializedAs("displayName")] private string _displayName;

        [Header("Visual")]
        [Tooltip("Loaded through Addressables when the game starts.")]
        [SerializeField] private AssetReferenceSprite _iconReference;

        [Header("Progression")]
        [Tooltip("Stackable rewards grow with the zone multiplier. Single items such as weapons, cosmetics and chests must stay off.")]
        [SerializeField, FormerlySerializedAs("scalesWithZone")] private bool _isScaledByZone;

        #endregion

        #region Properties

        public string Id
        {
            get { return _id; }
        }

        public string DisplayName
        {
            get { return _displayName; }
        }

        public Sprite Icon
        {
            get { return SpriteReferenceUtility.GetLoadedSprite(_iconReference); }
        }

        public bool IsScaledByZone
        {
            get { return _isScaledByZone; }
        }

        #endregion

        #region Public API

        public void CollectSpriteReferences(ISet<AssetReferenceSprite> references)
        {
            SpriteReferenceUtility.AddIfAssigned(references, _iconReference);
        }

        #endregion

        #region Editor

#if UNITY_EDITOR
        private void OnValidate()
        {
            AssignIdFromAsset();
        }

        public void AssignIdFromAsset()
        {
            string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);

            if (string.IsNullOrEmpty(assetPath))
            {
                return;
            }

            string assetGuid = UnityEditor.AssetDatabase.AssetPathToGUID(assetPath);

            if (_id != assetGuid)
            {
                _id = assetGuid;
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
#endif

        #endregion
    }
}