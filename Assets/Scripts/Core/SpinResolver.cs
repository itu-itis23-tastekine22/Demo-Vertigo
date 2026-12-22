using System;

namespace VertigoWheel.Core
{
    public sealed class SpinResolver
    {
        #region Constants

        private const int FIRST_SLICE_INDEX = 0;

        #endregion

        #region Fields

        private readonly IRandomProvider _randomProvider;

        #endregion

        #region Constructor

        public SpinResolver(IRandomProvider randomProvider)
        {
            if (randomProvider == null)
            {
                throw new ArgumentNullException(nameof(randomProvider));
            }

            _randomProvider = randomProvider;
        }

        #endregion

        #region Public API

        public int ResolveSliceIndex(int sliceCount)
        {
            if (sliceCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sliceCount), "A wheel needs at least one slice.");
            }

            return _randomProvider.Range(FIRST_SLICE_INDEX, sliceCount);
        }

        #endregion
    }
}