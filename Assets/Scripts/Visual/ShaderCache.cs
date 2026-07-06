using UnityEngine;

namespace RedShift.Visual
{
    public static class ShaderCache
    {
        static Shader _lit;
        static Shader _particle;
        static Shader _unlit;
        static Shader _skybox;

        public static Shader Lit => _lit ??= Find("Standard");

        public static Shader Particle => _particle ??= Find(
            "Particles/Standard Unlit",
            "Legacy Shaders/Particles/Alpha Blended Premultiply");

        public static Shader Unlit => _unlit ??= Find(
            "Unlit/Color",
            "Sprites/Default");

        public static Shader Skybox => _skybox ??= Find(
            "Skybox/Panoramic",
            "Skybox/6 Sided",
            "Skybox/Cubemap",
            "Skybox/Procedural");

        public static Material CreateMaterial(Shader shader)
        {
            if (shader == null)
                throw new System.InvalidOperationException("[ShaderCache] Nenhum shader disponível no build.");

            return new Material(shader);
        }

        public static void ApplyColor(Material mat, Color color)
        {
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", color);
        }

        public static void ApplyMainTex(Material mat, Texture tex)
        {
            if (mat.HasProperty("_BaseMap"))
                mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex"))
                mat.SetTexture("_MainTex", tex);
        }

        static Shader Find(params string[] names)
        {
            foreach (var name in names)
            {
                var shader = Shader.Find(name);
                if (shader != null)
                    return shader;
            }

            Debug.LogWarning($"[ShaderCache] Shaders não encontrados: {string.Join(", ", names)}");
            return null;
        }
    }
}
