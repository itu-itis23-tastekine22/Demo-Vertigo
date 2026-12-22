using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace VertigoWheel.EditorTools
{
    public static class SpriteReferenceMigration
    {
        #region Constants

        private const string MENU_PATH = "Tools/Vertigo Wheel/Migrate Sprites To Addressables";
        private const string GUID_PROPERTY = "m_AssetGUID";

        #endregion

        #region Menu

        [MenuItem(MENU_PATH)]
        private static void Migrate()
        {
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            int migratedCount = 0;

            migratedCount += MigrateAssets(settings, "t:RewardData", ("_icon", "_iconReference"));
            migratedCount += MigrateAssets(settings, "t:WheelConfig", ("_baseSprite", "_baseSpriteReference"), ("_indicatorSprite", "_indicatorSpriteReference"));
            migratedCount += MigrateAssets(settings, "t:ZoneTypeData", ("_zoneBarSprite", "_zoneBarSpriteReference"));
            migratedCount += MigrateAssets(settings, "t:ZoneSettings", ("_bombIcon", "_bombIconReference"));

            AddSpriteAtlases(settings);
            AssetDatabase.SaveAssets();

            Debug.Log($"Migrated {migratedCount} sprite references to Addressables.");
        }

        #endregion

        #region Helpers

        private static int MigrateAssets(AddressableAssetSettings settings, string filter, params (string SpriteField, string ReferenceField)[] fieldPairs)
        {
            int migratedCount = 0;
            string[] assetGuids = AssetDatabase.FindAssets(filter);

            for (int assetIndex = 0; assetIndex < assetGuids.Length; assetIndex++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(assetGuids[assetIndex]);
                Object asset = AssetDatabase.LoadMainAssetAtPath(assetPath);
                SerializedObject serialized = new SerializedObject(asset);

                for (int pairIndex = 0; pairIndex < fieldPairs.Length; pairIndex++)
                {
                    Object sprite = serialized.FindProperty(fieldPairs[pairIndex].SpriteField).objectReferenceValue;

                    if (!sprite)
                    {
                        continue;
                    }

                    string spriteGuid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(sprite));
                    settings.CreateOrMoveEntry(spriteGuid, settings.DefaultGroup);

                    SerializedProperty reference = serialized.FindProperty(fieldPairs[pairIndex].ReferenceField);
                    reference.FindPropertyRelative(GUID_PROPERTY).stringValue = spriteGuid;
                    migratedCount++;
                }

                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            return migratedCount;
        }

        private static void AddSpriteAtlases(AddressableAssetSettings settings)
        {
            string[] atlasGuids = AssetDatabase.FindAssets("t:SpriteAtlas");

            for (int atlasIndex = 0; atlasIndex < atlasGuids.Length; atlasIndex++)
            {
                settings.CreateOrMoveEntry(atlasGuids[atlasIndex], settings.DefaultGroup);
            }
        }

        #endregion
    }
}