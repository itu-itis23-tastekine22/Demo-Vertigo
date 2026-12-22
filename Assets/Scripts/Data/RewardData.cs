using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.AddressableAssets;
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
        [SerializeField, FormerlySerializedAs("icon")] private Sprite _icon;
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
            get { return _icon; }
        }

        public bool IsScaledByZone
        {
            get { return _isScaledByZone; }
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