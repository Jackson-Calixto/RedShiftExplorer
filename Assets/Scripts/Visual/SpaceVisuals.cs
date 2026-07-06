using UnityEngine;

namespace RedShift.Visual
{
    public static class SpaceVisuals
    {
        public static void ApplyEnvironment()
        {
            ArtLibrary.Initialize();
            MaterialBank.Initialize();

            var skybox = CreateStarSkybox();
            if (skybox != null)
                RenderSettings.skybox = skybox;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.08f, 0.1f, 0.18f);
            RenderSettings.ambientEquatorColor = new Color(0.04f, 0.05f, 0.1f);
            RenderSettings.ambientGroundColor = new Color(0.02f, 0.02f, 0.04f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.02f, 0.03f, 0.07f);
            RenderSettings.fogDensity = 0.003f;
            RenderSettings.reflectionIntensity = 0.35f;

            CreateStarParticles();
            CreateDistantNebula();
            CreateAsteroidField();
            PostProcessSetup.CreateBloom();
        }

        public static Material CreateSurface(Color color, float metallic = 0.5f, float smoothness = 0.65f)
        {
            var mat = ShaderCache.CreateMaterial(ShaderCache.Lit);
            ShaderCache.ApplyColor(mat, color);
            mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness"))
                mat.SetFloat("_Glossiness", smoothness);
            return mat;
        }

        public static Material CreateEmissive(Color color, float intensity = 2f, float metallic = 0.2f, float smoothness = 0.9f)
        {
            var mat = CreateSurface(color, metallic, smoothness);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * intensity);
            if (mat.HasProperty("_EmissiveColor"))
                mat.SetColor("_EmissiveColor", color * intensity);
            return mat;
        }

        public static Material CreateParticleMaterial()
        {
            var mat = ShaderCache.CreateMaterial(ShaderCache.Particle);
            ShaderCache.ApplyColor(mat, Color.white);
            return mat;
        }

        public static void SetupLighting()
        {
            var sun = Object.FindObjectOfType<Light>();
            if (sun == null)
            {
                var go = new GameObject("Sun");
                sun = go.AddComponent<Light>();
            }

            sun.type = LightType.Directional;
            sun.color = new Color(0.85f, 0.9f, 1f);
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);

            CreateFillLight("Fill Light", new Vector3(-20f, 10f, -10f), new Color(0.4f, 0.5f, 0.9f), 0.35f);
            CreateFillLight("Rim Light", new Vector3(15f, 8f, 25f), new Color(1f, 0.55f, 0.35f), 0.25f);
        }

        static void CreateFillLight(string name, Vector3 pos, Color color, float intensity)
        {
            var go = new GameObject(name);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = 80f;
            go.transform.position = pos;
        }

        static Material CreateStarSkybox()
        {
            var skyShader = ShaderCache.Skybox;
            if (skyShader == null)
            {
                Debug.LogWarning("[Visual] Skybox shader indisponível; usando ambiente sem skybox.");
                return null;
            }

            const int w = 2048;
            const int h = 1024;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;

            var pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = new Color(0.01f, 0.015f, 0.04f);

            var rng = new System.Random(42);
            for (int i = 0; i < 2800; i++)
            {
                int x = rng.Next(w);
                int y = rng.Next(h);
                float b = 0.4f + (float)rng.NextDouble() * 0.6f;
                pixels[y * w + x] = new Color(b * 0.9f, b * 0.95f, b);
            }

            for (int i = 0; i < 120; i++)
            {
                int x = rng.Next(w);
                int y = rng.Next(h);
                float b = 0.8f + (float)rng.NextDouble() * 0.2f;
                SetPixelSafe(pixels, w, h, x, y, new Color(b * 0.7f, b * 0.85f, b));
                SetPixelSafe(pixels, w, h, x + 1, y, new Color(b * 0.5f, b * 0.7f, b) * 0.5f);
            }

            tex.SetPixels(pixels);
            tex.Apply();

            var sky = new Material(skyShader);
            sky.SetTexture("_MainTex", tex);
            sky.SetColor("_Tint", new Color(0.5f, 0.6f, 0.85f));
            sky.SetFloat("_Exposure", 1.15f);
            return sky;
        }

        static void SetPixelSafe(Color[] pixels, int w, int h, int x, int y, Color c)
        {
            x = (x % w + w) % w;
            y = Mathf.Clamp(y, 0, h - 1);
            pixels[y * w + x] = Color.Lerp(pixels[y * w + x], c, 0.85f);
        }

        static void CreateStarParticles()
        {
            var go = new GameObject("Starfield Particles");
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 999f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.12f);
            main.startColor = new Color(0.8f, 0.9f, 1f, 0.7f);
            main.maxParticles = 4000;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 0;
            ps.Emit(2500);

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 120f;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = CreateParticleMaterial();
        }

        static void CreateDistantNebula()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "Nebula Glow";
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.position = new Vector3(-60f, 25f, 80f);
            go.transform.rotation = Quaternion.Euler(10f, 140f, 0f);
            go.transform.localScale = new Vector3(90f, 50f, 1f);
            var mat = CreateEmissive(new Color(0.35f, 0.15f, 0.55f), 0.35f, 0f, 0.1f);
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.renderQueue = 3000;
            mat.color = new Color(0.35f, 0.15f, 0.55f, 0.18f);
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", new Color(0.35f, 0.15f, 0.55f, 0.18f));
            go.GetComponent<Renderer>().material = mat;
        }

        static void CreateAsteroidField()
        {
            var root = new GameObject("Asteroid Field");
            var rng = new System.Random(7);
            var meshes = new[] { ArtLibrary.RockSmall, ArtLibrary.Rock, ArtLibrary.RockTallOre };
            var mat = MaterialBank.Rock;

            for (int i = 0; i < 40; i++)
            {
                var mesh = meshes[rng.Next(meshes.Length)] ?? meshes[0];
                if (mesh == null) continue;

                var asteroid = new GameObject($"Asteroid_{i}");
                asteroid.transform.SetParent(root.transform);
                asteroid.transform.position = new Vector3(
                    (float)(rng.NextDouble() * 100 - 50),
                    (float)(rng.NextDouble() * 8 - 2),
                    (float)(rng.NextDouble() * 90 + 5));
                float s = 0.4f + (float)rng.NextDouble() * 1.4f;
                asteroid.transform.localScale = Vector3.one * s;
                asteroid.transform.rotation = Quaternion.Euler(
                    (float)rng.NextDouble() * 360f,
                    (float)rng.NextDouble() * 360f,
                    (float)rng.NextDouble() * 360f);

                var mf = asteroid.AddComponent<MeshFilter>();
                mf.sharedMesh = mesh;
                asteroid.AddComponent<MeshRenderer>().sharedMaterial = mat;
            }
        }

        public static GameObject BuildBaseStation(Vector3 position)
        {
            var root = new GameObject("BaseStation");
            root.transform.position = position;

            if (ArtLibrary.StructureBottom != null)
            {
                ArtLibrary.CreateMeshPart(root.transform, "Platform", ArtLibrary.StructureBottom, MaterialBank.Metal,
                    Vector3.zero, Vector3.one * 3f);
            }

            if (ArtLibrary.StructureCross != null)
            {
                ArtLibrary.CreateMeshPart(root.transform, "Tower", ArtLibrary.StructureCross, MaterialBank.Metal,
                    new Vector3(0f, 2f, 0f), Vector3.one * 2.2f);
            }

            if (ArtLibrary.Satellite != null)
            {
                ArtLibrary.CreateMeshPart(root.transform, "Dish", ArtLibrary.Satellite, MaterialBank.Metal,
                    new Vector3(0f, 4.5f, 0f), Vector3.one * 1.8f, Quaternion.Euler(0f, 45f, 0f));
            }

            if (ArtLibrary.Crater != null)
            {
                ArtLibrary.CreateMeshPart(root.transform, "LandingPad", ArtLibrary.Crater, MaterialBank.Rock,
                    new Vector3(4f, 0.1f, 4f), Vector3.one * 1.2f);
                ArtLibrary.CreateMeshPart(root.transform, "LandingPad2", ArtLibrary.Crater, MaterialBank.Rock,
                    new Vector3(-4f, 0.1f, -3f), Vector3.one * 1f);
            }

            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.transform.SetParent(root.transform);
            ring.transform.localPosition = new Vector3(0f, 3.8f, 0f);
            ring.transform.localScale = new Vector3(4.5f, 0.15f, 4.5f);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.GetComponent<Renderer>().material = MaterialBank.EmissiveBlue;

            var beacon = new GameObject("Base Beacon");
            beacon.transform.SetParent(root.transform);
            beacon.transform.localPosition = new Vector3(0f, 6f, 0f);
            var beaconLight = beacon.AddComponent<Light>();
            beaconLight.type = LightType.Point;
            beaconLight.color = new Color(0.3f, 0.85f, 1f);
            beaconLight.intensity = 2.5f;
            beaconLight.range = 22f;

            return root;
        }

        public static GameObject BuildDeposit(Vector3 position)
        {
            var root = new GameObject("ResourceDeposit");
            root.transform.position = position;
            var rng = new System.Random(99);
            var rockMesh = ArtLibrary.RockOre ?? ArtLibrary.Rock;
            var smallMesh = ArtLibrary.RockSmall ?? rockMesh;

            for (int i = 0; i < 7; i++)
            {
                var mesh = i == 0 ? rockMesh : smallMesh;
                if (mesh == null) continue;

                var rock = ArtLibrary.CreateMeshPart(root.transform, $"Rock_{i}", mesh,
                    i == 0 ? MaterialBank.RockOre : MaterialBank.Rock,
                    new Vector3(
                        (float)(rng.NextDouble() * 2.4 - 1.2),
                        (float)(rng.NextDouble() * 1.2 - 0.4),
                        (float)(rng.NextDouble() * 2.4 - 1.2)),
                    Vector3.one * (1f + (float)rng.NextDouble() * 1.2f),
                    Quaternion.Euler(
                        (float)rng.NextDouble() * 360f,
                        (float)rng.NextDouble() * 360f,
                        (float)rng.NextDouble() * 360f));
            }

            if (ArtLibrary.RockTallOre != null)
            {
                ArtLibrary.CreateMeshPart(root.transform, "OreSpire", ArtLibrary.RockTallOre, MaterialBank.RockOre,
                    new Vector3(0f, 1.2f, 0f), Vector3.one * 1.4f);
            }

            var core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            core.name = "CrystalCore";
            core.transform.SetParent(root.transform);
            core.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            core.transform.localScale = Vector3.one * 0.7f;
            Object.Destroy(core.GetComponent<Collider>());
            core.GetComponent<Renderer>().material = MaterialBank.Crystal;

            var glow = new GameObject("Deposit Glow");
            glow.transform.SetParent(root.transform);
            var light = glow.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.4f, 0.9f, 1f);
            light.intensity = 2f;
            light.range = 16f;

            root.AddComponent<IdleSpin>().speed = 4f;
            return root;
        }

        public static GameObject BuildShip(Vector3 position, Quaternion rotation)
        {
            var root = new GameObject("Ship");
            root.transform.position = position;
            root.transform.rotation = rotation;

            if (ArtLibrary.Ship != null)
            {
                ArtLibrary.CreateMeshPart(root.transform, "Hull", ArtLibrary.Ship, MaterialBank.Metal,
                    Vector3.zero, Vector3.one * 1.6f, Quaternion.Euler(0f, 180f, 0f));
            }
            else
            {
                var hull = new GameObject("Hull");
                hull.transform.SetParent(root.transform);
                var meshFilter = hull.AddComponent<MeshFilter>();
                meshFilter.sharedMesh = ProceduralMeshes.CreateShipHull();
                hull.AddComponent<MeshRenderer>().sharedMaterial = MaterialBank.Metal;
            }

            var engine = new GameObject("Engine Glow");
            engine.transform.SetParent(root.transform);
            engine.transform.localPosition = new Vector3(0f, 0f, -1.4f);
            var engineLight = engine.AddComponent<Light>();
            engineLight.type = LightType.Point;
            engineLight.color = new Color(0.4f, 0.7f, 1f);
            engineLight.intensity = 2.5f;
            engineLight.range = 8f;

            root.AddComponent<ShipThrusterVfx>();

            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.2f, 0f);
            collider.size = new Vector3(2.4f, 1f, 3.6f);

            return root;
        }
    }

    public class IdleSpin : MonoBehaviour
    {
        public float speed = 10f;
        void Update() => transform.Rotate(0f, speed * Time.deltaTime, 0f, Space.World);
    }
}
