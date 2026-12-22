using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using VertigoWheel.Data;

namespace VertigoWheel.Infrastructure
{
    public sealed class AddressableSpriteLoader
    {
        #region Fields

        private readonly List<AssetReferenceSprite> _loadedReferences = new List<AssetReferenceSprite>();

        #endregion

        #region Public API

        public IEnumerator LoadAll(ZoneSettings zoneSettings, RewardCatalog rewardCatalog)
        {
            HashSet<AssetReferenceSprite> references = new HashSet<AssetReferenceSprite>();
            zoneSettings.CollectSpriteReferences(references);
            rewardCatalog.CollectSpriteReferences(references);

            List<AsyncOperationHandle<Sprite>> handles = new List<AsyncOperationHandle<Sprite>>(references.Count);

            foreach (AssetReferenceSprite reference in references)
            {
                if (reference.OperationHandle.IsValid())
                {
                    continue;
                }

                handles.Add(reference.LoadAssetAsync<Sprite>());
                _loadedReferences.Add(reference);
            }

            for (int handleIndex = 0; handleIndex < handles.Count; handleIndex++)
            {
                yield return handles[handleIndex];
            }
        }

        public void ReleaseAll()
        {
            for (int referenceIndex = 0; referenceIndex < _loadedReferences.Count; referenceIndex++)
            {
                _loadedReferences[referenceIndex].ReleaseAsset();
            }

            _loadedReferences.Clear();
        }

        #endregion
    }
}