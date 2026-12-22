using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace VertigoWheel.Data
{
    public static class SpriteReferenceUtility
    {
        #region Public API

        public static Sprite GetLoadedSprite(AssetReferenceSprite reference)
        {
            if (reference == null)
            {
                return null;
            }

            return reference.Asset as Sprite;
        }

        public static void AddIfAssigned(ISet<AssetReferenceSprite> references, AssetReferenceSprite reference)
        {
            if (reference != null && reference.RuntimeKeyIsValid())
            {
                references.Add(reference);
            }
        }

        #endregion
    }
}