using UnityEngine;

namespace RedShift.Visual
{
    public static class MaterialBank
    {
        static Material _metal;
        static Material _rock;
        static Material _rockOre;
        static Material _crystal;
        static Material _emissiveBlue;

        public static void Initialize()
        {
            _metal = LoadMat("Metal");
            _rock = LoadMat("Rock");
            _rockOre = LoadMat("RockOre");
            _crystal = LoadMat("Crystal");
            _emissiveBlue = LoadMat("EmissiveBlue");

            if (_metal == null)
                Debug.LogWarning("[Art] Materiais empacotados ausentes; usando fallback runtime.");
        }

        static Material LoadMat(string name) =>
            Resources.Load<Material>($"Art/Materials/{name}");

        public static Material Metal => _metal ?? Fallback(new Color(0.75f, 0.78f, 0.85f), 0.85f, 0.75f);
        public static Material Rock => _rock ?? Fallback(new Color(0.35f, 0.28f, 0.22f), 0.05f, 0.25f);
        public static Material RockOre => _rockOre ?? Fallback(new Color(0.45f, 0.35f, 0.22f), 0.1f, 0.35f);
        public static Material Crystal => _crystal ?? EmissiveFallback(new Color(0.25f, 0.85f, 1f), 2.5f);
        public static Material EmissiveBlue => _emissiveBlue ?? EmissiveFallback(new Color(0.2f, 0.75f, 1f), 1.8f);

        static Material Fallback(Color color, float metallic, float smoothness)
        {
            var mat = ShaderCache.CreateMaterial(ShaderCache.Lit);
            ShaderCache.ApplyColor(mat, color);
            mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Glossiness"))
                mat.SetFloat("_Glossiness", smoothness);
            return mat;
        }

        static Material EmissiveFallback(Color color, float intensity)
        {
            var mat = Fallback(color * 0.4f, 0.3f, 0.9f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * intensity);
            return mat;
        }
    }
}
