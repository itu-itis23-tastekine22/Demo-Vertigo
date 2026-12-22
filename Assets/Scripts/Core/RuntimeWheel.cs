using System.Collections.Generic;
using VertigoWheel.Data;

namespace VertigoWheel.Core
{
    public sealed class RuntimeWheel
    {
        #region Fields

        private readonly ZoneTypeData _zoneType;
        private readonly WheelConfig _config;
        private readonly List<ISliceOutcome> _slices;

        #endregion

        #region Constructor

        public RuntimeWheel(ZoneTypeData zoneType, WheelConfig config, List<ISliceOutcome> slices)
        {
            _zoneType = zoneType;
            _config = config;
            _slices = slices;
        }

        #endregion

        #region Properties

        public ZoneTypeData ZoneType
        {
            get { return _zoneType; }
        }

        public WheelConfig Config
        {
            get { return _config; }
        }

        public IReadOnlyList<ISliceOutcome> Slices
        {
            get { return _slices; }
        }

        #endregion
    }
}