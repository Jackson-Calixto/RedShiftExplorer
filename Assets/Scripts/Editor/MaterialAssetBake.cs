#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using RedShift.Visual;

namespace RedShift.Editor
{
    public static class MaterialAssetBake
    {
        const string MatDir = "Assets/Resources/Art/Materials";
        const string TexDir = "Assets/Resources/Art/Textures";

        public static void Bake()
        {
            Directory.CreateDirectory(MatDir);
            Directory.CreateDirectory(TexDir);

            var metalTex = SaveTexture("metal_proc", ProceduralTextures.CreateMetal());
            var rockTex = SaveTexture("rock_proc", ProceduralTextures.CreateRock());
            var oreTex = SaveTexture("ore_proc", ProceduralTextures.CreateRock(77));
            var crystalTex = SaveTexture("crystal_proc", ProceduralTextures.CreateCrystal());

            CreateStandard("Metal", metalTex, Color.white, 0.85f, 0.75f);
            CreateStandard("Rock", rockTex, Color.white, 0.05f, 0.25f);
            CreateStandard("RockOre", oreTex, Color.white, 0.1f, 0.35f);
            CreateEmissive("Crystal", crystalTex, new Color(0.25f, 0.85f, 1f), 2.5f);
            CreateEmissive("EmissiveBlue", null, new Color(0.2f, 0.75f, 1f), 1.8f);

            AssetDatabase.SaveAssets();
            Debug.Log("[Build] Materiais Standard salvos em Resources/Art/Materials.");
        }

        static Texture2D SaveTexture(string name, Texture2D tex)
        {
            var path = $"{TexDir}/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static void CreateStandard(string name, Texture2D albedo, Color tint, float metallic, float smoothness)
        {
            var shader = Shader.Find("Standard");
            var mat = new Material(shader);
            mat.SetColor("_Color", tint);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smoothness);
            if (albedo != null)
                mat.SetTexture("_MainTex", albedo);

            SaveOrUpdate(name, mat);
        }

        static void CreateEmissive(string name, Texture2D albedo, Color color, float intensity)
        {
            var shader = Shader.Find("Standard");
            var mat = new Material(shader);
            mat.SetColor("_Color", color * 0.4f);
            mat.SetFloat("_Metallic", 0.3f);
            mat.SetFloat("_Glossiness", 0.9f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * intensity);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            if (albedo != null)
                mat.SetTexture("_MainTex", albedo);

            SaveOrUpdate(name, mat);
        }

        static void SaveOrUpdate(string name, Material mat)
        {
            var path = $"{MatDir}/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
                EditorUtility.CopySerialized(mat, existing);
            else
                AssetDatabase.CreateAsset(mat, path);
        }
    }
}
#endif
