#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace RedShift.Editor
{
    public static class ShaderIncludeSetup
    {
        static readonly string[] RequiredShaderNames =
        {
            "Skybox/Panoramic",
            "Skybox/6 Sided",
            "Standard",
            "Particles/Standard Unlit",
            "Unlit/Color",
            "Sprites/Default"
        };

        public static void EnsureAlwaysIncluded()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (assets == null || assets.Length == 0)
            {
                Debug.LogWarning("[Build] GraphicsSettings não encontrado para incluir shaders.");
                return;
            }

            var graphicsSettings = new SerializedObject(assets[0]);
            var shaders = graphicsSettings.FindProperty("m_AlwaysIncludedShaders");
            var added = 0;

            foreach (var name in RequiredShaderNames)
            {
                var shader = Shader.Find(name);
                if (shader == null)
                    continue;

                if (ContainsShader(shaders, shader))
                    continue;

                shaders.InsertArrayElementAtIndex(shaders.arraySize);
                shaders.GetArrayElementAtIndex(shaders.arraySize - 1).objectReferenceValue = shader;
                added++;
            }

            if (added > 0)
            {
                graphicsSettings.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
                Debug.Log($"[Build] {added} shader(s) adicionado(s) a Always Included Shaders.");
            }
        }

        static bool ContainsShader(SerializedProperty shaders, Shader shader)
        {
            for (var i = 0; i < shaders.arraySize; i++)
            {
                if (shaders.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                    return true;
            }

            return false;
        }
    }
}
#endif
