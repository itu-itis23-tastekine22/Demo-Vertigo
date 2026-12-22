using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;

namespace VertigoWheel.Data
{
    [CreateAssetMenu(fileName = "Wheel_New", menuName = "Wheel Game/Wheel Config")]
    public class WheelConfig : ScriptableObject
    {
        #region Constants

        public const int REQUIRED_SLICE_COUNT = 8;

        #endregion

        #region Serialized Fields

        [Header("Visual")]
        [SerializeField] private AssetReferenceSprite _baseSpriteReference;
        [SerializeField] private AssetReferenceSprite _indicatorSpriteReference;

        [Header("Slices")]
        [Tooltip("Reward slices only. The bomb is placed at runtime by the wheel builder.")]
        [SerializeField, FormerlySerializedAs("slices")] private List<WheelSliceData> _slices = new List<WheelSliceData>();

        #endregion

        #region Properties

        public Sprite BaseSprite
        {
            get { return SpriteReferenceUtility.GetLoadedSprite(_baseSpriteReference); }
        }

        public Sprite IndicatorSprite
        {
            get { return SpriteReferenceUtility.GetLoadedSprite(_indicatorSpriteReference); }
        }

        public IReadOnlyList<WheelSliceData> Slices
        {
            get { return _slices; }
        }

        #endregion

        #region Public API

        public bool TryValidate(out string error)
        {
            if (_slices.Count != REQUIRED_SLICE_COUNT)
            {
                error = $"{name} must have exactly {REQUIRED_SLICE_COUNT} slices but has {_slices.Count}.";
                return false;
            }

            for (int sliceIndex = 0; sliceIndex < _slices.Count; sliceIndex++)
            {
                if (_slices[sliceIndex] == null || _slices[sliceIndex].IsEmpty)
                {
                    error = $"{name} slice {sliceIndex} has no reward.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }

        public void CollectSpriteReferences(ISet<AssetReferenceSprite> references)
        {
            SpriteReferenceUtility.AddIfAssigned(references, _baseSpriteReference);
            SpriteReferenceUtility.AddIfAssigned(references, _indicatorSpriteReference);

            for (int sliceIndex = 0; sliceIndex < _slices.Count; sliceIndex++)
            {
                WheelSliceData slice = _slices[sliceIndex];

                if (slice != null && !slice.IsEmpty)
                {
                    slice.Data.CollectSpriteReferences(references);
                }
            }
        }

        #endregion

        #region Editor

#if UNITY_EDITOR
        private void OnValidate()
        {
            ResizeSlices();
            WarnAboutDuplicateRewards();
        }

        private void ResizeSlices()
        {
            while (_slices.Count < REQUIRED_SLICE_COUNT)
            {
                _slices.Add(new WheelSliceData());
            }

            while (_slices.Count > REQUIRED_SLICE_COUNT)
            {
                _slices.RemoveAt(_slices.Count - 1);
            }
        }

        private void WarnAboutDuplicateRewards()
        {
            if (!UnityEditor.EditorUtility.IsPersistent(this))
            {
                return;
            }

            HashSet<RewardData> seenRewards = new HashSet<RewardData>();

            for (int sliceIndex = 0; sliceIndex < _slices.Count; sliceIndex++)
            {
                WheelSliceData slice = _slices[sliceIndex];

                if (slice == null || slice.IsEmpty)
                {
                    continue;
                }

                if (!seenRewards.Add(slice.Data))
                {
                    Debug.LogWarning($"{name}: {slice.Data.name} appears on more than one slice.", this);
                }
            }
        }
#endif

        #endregion
    }
}