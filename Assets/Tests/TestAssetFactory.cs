using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VertigoWheel.Data;

namespace VertigoWheel.Tests
{
    internal sealed class TestAssetFactory
    {
        #region Fields

        private readonly List<ScriptableObject> _createdAssets = new List<ScriptableObject>();

        #endregion

        #region Public API

        public RewardData CreateReward(string id, bool isScaledByZone)
        {
            RewardData reward = Create<RewardData>(id);
            SerializedObject serialized = new SerializedObject(reward);

            serialized.FindProperty("_id").stringValue = id;
            serialized.FindProperty("_displayName").stringValue = id;
            serialized.FindProperty("_isScaledByZone").boolValue = isScaledByZone;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return reward;
        }

        public WheelConfig CreateWheel(string name, RewardData reward, int amount)
        {
            WheelConfig wheel = Create<WheelConfig>(name);
            SerializedObject serialized = new SerializedObject(wheel);
            SerializedProperty slices = serialized.FindProperty("_slices");

            slices.arraySize = WheelConfig.REQUIRED_SLICE_COUNT;

            for (int sliceIndex = 0; sliceIndex < slices.arraySize; sliceIndex++)
            {
                SerializedProperty slice = slices.GetArrayElementAtIndex(sliceIndex);
                slice.FindPropertyRelative("_data").objectReferenceValue = reward;
                slice.FindPropertyRelative("_amount").intValue = amount;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return wheel;
        }

        public ZoneTypeData CreateZoneType(string name, int interval, int priority, bool hasBomb, bool isLeaveAllowed, params (int StartZone, WheelConfig Wheel)[] tiers)
        {
            ZoneTypeData zoneType = Create<ZoneTypeData>(name);
            SerializedObject serialized = new SerializedObject(zoneType);

            serialized.FindProperty("_interval").intValue = interval;
            serialized.FindProperty("_priority").intValue = priority;
            serialized.FindProperty("_hasBomb").boolValue = hasBomb;
            serialized.FindProperty("_isLeaveAllowed").boolValue = isLeaveAllowed;

            SerializedProperty wheelTiers = serialized.FindProperty("_wheelTiers");
            wheelTiers.arraySize = tiers.Length;

            for (int tierIndex = 0; tierIndex < tiers.Length; tierIndex++)
            {
                SerializedProperty tier = wheelTiers.GetArrayElementAtIndex(tierIndex);
                tier.FindPropertyRelative("_startZone").intValue = tiers[tierIndex].StartZone;
                tier.FindPropertyRelative("_wheel").objectReferenceValue = tiers[tierIndex].Wheel;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return zoneType;
        }

        public ZoneSettings CreateZoneSettings(float rewardIncreaseRate, params ZoneTypeData[] zoneTypes)
        {
            ZoneSettings settings = Create<ZoneSettings>("ZoneSettings_Test");
            SerializedObject serialized = new SerializedObject(settings);

            serialized.FindProperty("_rewardIncreaseRate").floatValue = rewardIncreaseRate;

            SerializedProperty zoneTypeList = serialized.FindProperty("_zoneTypes");
            zoneTypeList.arraySize = zoneTypes.Length;

            for (int zoneTypeIndex = 0; zoneTypeIndex < zoneTypes.Length; zoneTypeIndex++)
            {
                zoneTypeList.GetArrayElementAtIndex(zoneTypeIndex).objectReferenceValue = zoneTypes[zoneTypeIndex];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return settings;
        }

        public void DestroyAll()
        {
            for (int assetIndex = 0; assetIndex < _createdAssets.Count; assetIndex++)
            {
                Object.DestroyImmediate(_createdAssets[assetIndex]);
            }

            _createdAssets.Clear();
        }

        #endregion

        #region Helpers

        private T Create<T>(string name) where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            asset.name = name;
            _createdAssets.Add(asset);
            return asset;
        }

        #endregion
    }
}