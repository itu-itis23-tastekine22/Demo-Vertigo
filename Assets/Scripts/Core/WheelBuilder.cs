using System;
using System.Collections.Generic;
using VertigoWheel.Data;

namespace VertigoWheel.Core
{
    public sealed class WheelBuilder
    {
        #region Fields

        private readonly ZoneSettings _zoneSettings;
        private readonly IRandomProvider _randomProvider;

        #endregion

        #region Constructor

        public WheelBuilder(ZoneSettings zoneSettings, IRandomProvider randomProvider)
        {
            if (!zoneSettings)
            {
                throw new ArgumentNullException(nameof(zoneSettings));
            }

            if (randomProvider == null)
            {
                throw new ArgumentNullException(nameof(randomProvider));
            }

            _zoneSettings = zoneSettings;
            _randomProvider = randomProvider;
        }

        #endregion

        #region Public API

        public RuntimeWheel Build(int zone)
        {
            ZoneTypeData zoneType = _zoneSettings.GetZoneType(zone);
            WheelConfig config = zoneType.GetWheel(zone);

            if (!config)
            {
                throw new InvalidOperationException($"{zoneType.name} has no wheel tier for zone {zone}.");
            }

            if (!config.TryValidate(out string error))
            {
                throw new InvalidOperationException(error);
            }

            List<ISliceOutcome> slices = CreateRewardSlices(config, zone);

            if (zoneType.HasBomb)
            {
                int bombSliceIndex = _randomProvider.Range(0, slices.Count);
                slices[bombSliceIndex] = new BombOutcome(_zoneSettings.BombIcon);
            }

            return new RuntimeWheel(zoneType, config, slices);
        }

        #endregion

        #region Helpers

        private List<ISliceOutcome> CreateRewardSlices(WheelConfig config, int zone)
        {
            List<ISliceOutcome> slices = new List<ISliceOutcome>(config.Slices.Count);

            for (int sliceIndex = 0; sliceIndex < config.Slices.Count; sliceIndex++)
            {
                WheelSliceData sliceData = config.Slices[sliceIndex];
                int amount = GetAmount(sliceData, zone);
                slices.Add(new RewardOutcome(sliceData.Data, amount));
            }

            return slices;
        }

        private int GetAmount(WheelSliceData sliceData, int zone)
        {
            if (!sliceData.Data.IsScaledByZone)
            {
                return sliceData.Amount;
            }

            return _zoneSettings.GetScaledAmount(sliceData.Amount, zone);
        }

        #endregion
    }
}