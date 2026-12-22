using UnityEngine;
using VertigoWheel.Core;

namespace VertigoWheel.Infrastructure
{
    public sealed class UnityRandomProvider : IRandomProvider
    {
        #region Public API

        public int Range(int minInclusive, int maxExclusive)
        {
            return Random.Range(minInclusive, maxExclusive);
        }

        #endregion
    }
}