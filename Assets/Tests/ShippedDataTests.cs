using NUnit.Framework;
using UnityEditor;
using VertigoWheel.Core;
using VertigoWheel.Data;
using System.Collections.Generic;

namespace VertigoWheel.Tests
{
    public class ShippedDataTests
    {
        #region Constants

        private const string ZONE_SETTINGS_PATH = "Assets/ScriptableObjects/ZoneSettings_Default.asset";
        private const string SAFE_ZONE_PATH = "Assets/ScriptableObjects/Zones/Zone_Safe.asset";
        private const string SUPER_ZONE_PATH = "Assets/ScriptableObjects/Zones/Zone_Super.asset";
        private const int BOMB_SLICE_INDEX = 0;

        #endregion

        #region Setup

        private ZoneSettings _zoneSettings;

        [SetUp]
        public void SetUp()
        {
            _zoneSettings = LoadAsset<ZoneSettings>(ZONE_SETTINGS_PATH);
        }

        #endregion

        #region Zone Types

        [TestCase(30)]
        [TestCase(60)]
        public void ShippedSettings_EveryThirtiethZone_ResolvesToSuperZone(int zone)
        {
            ZoneTypeData superZone = LoadAsset<ZoneTypeData>(SUPER_ZONE_PATH);

            Assert.AreSame(superZone, _zoneSettings.GetZoneType(zone));
        }

        [TestCase(5)]
        [TestCase(10)]
        [TestCase(25)]
        public void ShippedSettings_EveryFifthZone_ResolvesToSafeZone(int zone)
        {
            ZoneTypeData safeZone = LoadAsset<ZoneTypeData>(SAFE_ZONE_PATH);

            Assert.AreSame(safeZone, _zoneSettings.GetZoneType(zone));
        }

        #endregion

        #region Reward Progression

        [Test]
        public void ShippedSettings_StackableRewardsAtZoneTwentyNine_ExceedZoneTwentyOne()
        {
            WheelBuilder builder = new WheelBuilder(_zoneSettings, new QueueRandomProvider(BOMB_SLICE_INDEX, BOMB_SLICE_INDEX));
            RuntimeWheel earlyWheel = builder.Build(21);
            RuntimeWheel lateWheel = builder.Build(29);
            int comparedSliceCount = 0;

                        for (int sliceIndex = 0; sliceIndex < earlyWheel.Slices.Count; sliceIndex++)
            {
                if (sliceIndex == BOMB_SLICE_INDEX)
                {
                    continue;
                }

                RewardOutcome earlyReward = earlyWheel.Slices[sliceIndex] as RewardOutcome;
                RewardOutcome lateReward = lateWheel.Slices[sliceIndex] as RewardOutcome;

                if (earlyReward == null || lateReward == null || !earlyReward.Reward.IsScaledByZone)
                {
                    continue;
                }

                Assert.Greater(lateReward.Amount, earlyReward.Amount, $"{earlyReward.Reward.name} did not grow between zone 21 and zone 29.");
                comparedSliceCount++;
            }

            Assert.Greater(comparedSliceCount, 0, "No stackable rewards found on the zone 21 wheel. Check Is Scaled By Zone on the reward assets.");
        }

        #endregion

                #region Wheel Data

        [Test]
        public void ShippedWheels_AreValid()
        {
            string[] wheelGuids = AssetDatabase.FindAssets("t:WheelConfig");

            for (int guidIndex = 0; guidIndex < wheelGuids.Length; guidIndex++)
            {
                WheelConfig wheel = LoadAsset<WheelConfig>(AssetDatabase.GUIDToAssetPath(wheelGuids[guidIndex]));

                Assert.IsTrue(wheel.TryValidate(out string error), error);
            }
        }

        [Test]
        public void ShippedWheels_HaveNoDuplicateRewards()
        {
            string[] wheelGuids = AssetDatabase.FindAssets("t:WheelConfig");

            for (int guidIndex = 0; guidIndex < wheelGuids.Length; guidIndex++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(wheelGuids[guidIndex]);
                WheelConfig wheel = LoadAsset<WheelConfig>(assetPath);
                HashSet<RewardData> seenRewards = new HashSet<RewardData>();

                for (int sliceIndex = 0; sliceIndex < wheel.Slices.Count; sliceIndex++)
                {
                    RewardData reward = wheel.Slices[sliceIndex].Data;

                    Assert.IsTrue(seenRewards.Add(reward), $"{assetPath} has {reward.name} on more than one slice.");
                }
            }
        }

        #endregion
        

        #region Helpers

        private static T LoadAsset<T>(string path) where T : UnityEngine.Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            Assert.IsTrue(asset, $"Asset not found at {path}.");
            return asset;
        }

        #endregion
    }
}