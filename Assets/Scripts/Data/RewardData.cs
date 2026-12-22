using UnityEngine;
using UnityEngine.Serialization;

namespace VertigoWheel.Data
{
    [CreateAssetMenu(fileName = "Reward_New", menuName = "Wheel Game/Reward Data")]
    public class RewardData : ScriptableObject
    {
        #region Serialized Fields

        [Header("Definition")]
        [SerializeField, FormerlySerializedAs("displayName")] private string _displayName;

        [Header("Visual")]
        [SerializeField, FormerlySerializedAs("icon")] private Sprite _icon;

        [Header("Progression")]
        [Tooltip("Stackable rewards grow with the zone multiplier. Single items such as weapons, cosmetics and chests must stay off.")]
        [SerializeField, FormerlySerializedAs("scalesWithZone")] private bool _isScaledByZone;

        #endregion

        #region Properties

        public string Id
        {
            get { return name; }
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
    }
}