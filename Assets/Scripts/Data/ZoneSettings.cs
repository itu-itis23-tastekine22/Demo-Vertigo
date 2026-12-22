using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;

namespace VertigoWheel.Data
{
    [CreateAssetMenu(fileName = "ZoneSettings", menuName = "Wheel Game/Zone Settings")]
    public class ZoneSettings : ScriptableObject
    {
        #region Serialized Fields

        [Header("Zone Types")]
        [SerializeField] private List<ZoneTypeData> _zoneTypes = new List<ZoneTypeData>();

        [Header("Reward Scaling")]
        [Tooltip("Multiplier added per zone for rewards that scale with the zone.")]
        [SerializeField, FormerlySerializedAs("rewardIncreaseRate"), Min(0f)] private float _rewardIncreaseRate = 0.1f;

        [Header("Bomb")]
        [SerializeField] private AssetReferenceSprite _bombIconReference;

        #endregion

        #region Properties

        public Sprite BombIcon
        {
            get { return SpriteReferenceUtility.GetLoadedSprite(_bombIconReference); }
        }

        #endregion

        #region Public API

        public ZoneTypeData GetZoneType(int zone)
        {
            ZoneTypeData selectedType = null;

            for (int zoneTypeIndex = 0; zoneTypeIndex < _zoneTypes.Count; zoneTypeIndex++)
            {
                ZoneTypeData zoneType = _zoneTypes[zoneTypeIndex];

                if (!zoneType || !zoneType.Matches(zone))
                {
                    continue;
                }

                if (!selectedType || zoneType.Priority > selectedType.Priority)
                {
                    selectedType = zoneType;
                }
            }

            if (!selectedType)
            {
                throw new InvalidOperationException($"No zone type matches zone {zone}. Add a zone type with interval 1.");
            }

            return selectedType;
        }

        public int GetScaledAmount(int baseAmount, int zone)
        {
            float multiplier = 1f + (zone - 1) * _rewardIncreaseRate;
            return Mathf.RoundToInt(baseAmount * multiplier);
        }

        public void CollectSpriteReferences(ISet<AssetReferenceSprite> references)
        {
            SpriteReferenceUtility.AddIfAssigned(references, _bombIconReference);

            for (int zoneTypeIndex = 0; zoneTypeIndex < _zoneTypes.Count; zoneTypeIndex++)
            {
                ZoneTypeData zoneType = _zoneTypes[zoneTypeIndex];

                if (zoneType)
                {
                    zoneType.CollectSpriteReferences(references);
                }
            }
        }

        #endregion

        #region Editor Validation

#if UNITY_EDITOR
        private void OnValidate()
        {
            for (int candidateIndex = 0; candidateIndex < _zoneTypes.Count; candidateIndex++)
            {
                for (int otherIndex = 0; otherIndex < _zoneTypes.Count; otherIndex++)
                {
                    if (candidateIndex != otherIndex)
                    {
                        ValidatePrecedence(_zoneTypes[candidateIndex], _zoneTypes[otherIndex]);
                    }
                }
            }
        }

        private void ValidatePrecedence(ZoneTypeData candidate, ZoneTypeData other)
        {
            if (!candidate || !other)
            {
                return;
            }

            bool isMoreSpecific = candidate.Interval > other.Interval && candidate.Interval % other.Interval == 0;

            if (isMoreSpecific && candidate.Priority <= other.Priority)
            {
                Debug.LogWarning($"{name}: {candidate.name} (every {candidate.Interval}) must have a higher priority than {other.name} (every {other.Interval}), otherwise it is never selected.", this);
            }

            bool isAmbiguous = candidate.Interval == other.Interval && candidate.Priority == other.Priority;

            if (isAmbiguous)
            {
                Debug.LogWarning($"{name}: {candidate.name} and {other.name} share the same interval and priority, so the selected zone type is ambiguous.", this);
            }
        }
#endif

        #endregion
    }
}