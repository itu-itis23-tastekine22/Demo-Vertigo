using System;
using UnityEngine;

namespace VertigoWheel.Data
{
    [Serializable]
    public class WheelTier
    {
        #region Serialized Fields

        [SerializeField, Min(1)] private int _startZone = 1;
        [SerializeField] private WheelConfig _wheel;

        #endregion

        #region Properties

        public int StartZone
        {
            get { return _startZone; }
        }

        public WheelConfig Wheel
        {
            get { return _wheel; }
        }

        #endregion
    }
}