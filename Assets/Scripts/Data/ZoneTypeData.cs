using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace VertigoWheel.Data
{
    [CreateAssetMenu(fileName = "Zone_New", menuName = "Wheel Game/Zone Type")]
    public class ZoneTypeData : ScriptableObject
    {
        #region Serialized Fields

        [Header("Occurrence")]
        [Tooltip("Applies to every zone divisible by this value. Use 1 for the default zone type.")]
        [SerializeField, Min(1)] private int _interval = 1;

        [Tooltip("When several zone types match the same zone, the highest priority wins.")]
        [SerializeField, Min(0)] private int _priority;

        [Header("Rules")]
        [SerializeField] private bool _hasBomb;
        [SerializeField] private bool _isLeaveAllowed;

        [Header("Visual")]
        [SerializeField] private AssetReferenceSprite _zoneBarSpriteReference;

        [Header("Wheel Header")]
        [SerializeField] private string _wheelTitle = "SPIN";
        [SerializeField] private string _wheelSubtitle;
        [SerializeField] private Color _titleColor = Color.white;

        [Header("Wheels")]
        [Tooltip("The tier with the highest start zone that is not above the current zone is used.")]
        [SerializeField] private List<WheelTier> _wheelTiers = new List<WheelTier>();

        #endregion

        #region Properties

        public int Interval
        {
            get { return _interval; }
        }

        public int Priority
        {
            get { return _priority; }
        }

        public bool HasBomb
        {
            get { return _hasBomb; }
        }

        public bool IsLeaveAllowed
        {
            get { return _isLeaveAllowed; }
        }

        public Sprite ZoneBarSprite
        {
            get { return SpriteReferenceUtility.GetLoadedSprite(_zoneBarSpriteReference); }
        }
        public string WheelTitle
        {
            get { return _wheelTitle; }
        }

        public string WheelSubtitle
        {
            get { return _wheelSubtitle; }
        }

        public Color TitleColor
        {
            get { return _titleColor; }
        }     

        #endregion

        #region Public API

        public bool Matches(int zone)
        {
            return zone > 0 && zone % _interval == 0;
        }

        public WheelConfig GetWheel(int zone)
        {
            WheelTier selectedTier = null;

            for (int tierIndex = 0; tierIndex < _wheelTiers.Count; tierIndex++)
            {
                WheelTier tier = _wheelTiers[tierIndex];

                if (tier == null || tier.StartZone > zone)
                {
                    continue;
                }

                if (selectedTier == null || tier.StartZone > selectedTier.StartZone)
                {
                    selectedTier = tier;
                }
            }

            if (selectedTier == null)
            {
                return null;
            }

            return selectedTier.Wheel;
        }

        public void CollectSpriteReferences(ISet<AssetReferenceSprite> references)
        {
            SpriteReferenceUtility.AddIfAssigned(references, _zoneBarSpriteReference);

            for (int tierIndex = 0; tierIndex < _wheelTiers.Count; tierIndex++)
            {
                WheelTier tier = _wheelTiers[tierIndex];

                if (tier != null && tier.Wheel)
                {
                    tier.Wheel.CollectSpriteReferences(references);
                }
            }
        }

        #endregion
    }
}