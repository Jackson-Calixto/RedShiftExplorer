using UnityEngine;

namespace RedShift.Visual
{
    public static class ProceduralTextures
    {
        public static Texture2D CreateRock(int seed = 42, int size = 256)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var rng = new System.Random(seed);

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size;
                float v = y / (float)size;
                float n = Mathf.PerlinNoise(u * 6f + seed, v * 6f + seed * 0.3f);
                float n2 = Mathf.PerlinNoise(u * 14f + 3f, v * 14f + 1f) * 0.35f;
                float ore = Mathf.PerlinNoise(u * 22f + 7f, v * 22f + 5f);
                float bright = n * 0.55f + n2 + 0.15f;
                var baseCol = new Color(0.32f, 0.26f, 0.2f) * (0.7f + bright);
                if (ore > 0.72f)
                    baseCol = Color.Lerp(baseCol, new Color(0.45f, 0.35f, 0.22f), (ore - 0.72f) * 3f);
                tex.SetPixel(x, y, baseCol);
            }

            tex.Apply(true);
            return tex;
        }

        public static Texture2D CreateMetal(int seed = 7, int size = 256)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size;
                float v = y / (float)size;
                float scratch = Mathf.PerlinNoise(u * 40f, v * 2f + seed) * 0.08f;
                float panel = Mathf.Repeat(u * 8f, 1f) < 0.03f || Mathf.Repeat(v * 8f, 1f) < 0.03f ? 0.06f : 0f;
                float tone = 0.55f + scratch + panel;
                tex.SetPixel(x, y, new Color(tone * 0.82f, tone * 0.86f, tone * 0.92f));
            }

            tex.Apply(true);
            return tex;
        }

        public static Texture2D CreateCrystal(int size = 128)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGB24, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var center = new Vector2(size * 0.5f, size * 0.5f);

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center) / (size * 0.5f);
                float glow = Mathf.Clamp01(1f - d);
                glow = Mathf.Pow(glow, 1.8f);
                tex.SetPixel(x, y, Color.Lerp(new Color(0.05f, 0.2f, 0.35f), new Color(0.3f, 0.9f, 1f), glow));
            }

            tex.Apply();
            return tex;
        }
    }
}
