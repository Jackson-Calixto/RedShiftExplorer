#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace RedShift.Editor
{
    public static class ArtImportSetup
    {
        public static void EnsureImported()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            var models = new[]
            {
                "Assets/Resources/Art/Models/spaceCraft3.fbx",
                "Assets/Resources/Art/Models/rocksOre.fbx",
                "Assets/Resources/Art/Models/rocksSmall.fbx",
                "Assets/Resources/Art/Models/rocksTallOre.fbx",
                "Assets/Resources/Art/Models/rocks.fbx",
                "Assets/Resources/Art/Models/satelliteDishLarge.fbx",
                "Assets/Resources/Art/Models/metalStructureCross.fbx",
                "Assets/Resources/Art/Models/metalStructureBottom.fbx",
                "Assets/Resources/Art/Models/craterLarge.fbx"
            };

            foreach (var path in models)
            {
                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null) continue;

                importer.globalScale = 1f;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.SaveAndReimport();
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[Build] Modelos Kenney importados.");
        }
    }
}
#endif
