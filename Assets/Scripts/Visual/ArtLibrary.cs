using UnityEngine;

namespace RedShift.Visual
{
    public static class ArtLibrary
    {
        static bool _ready;
        static Mesh _ship;
        static Mesh _rockOre;
        static Mesh _rockSmall;
        static Mesh _rockTallOre;
        static Mesh _rock;
        static Mesh _satellite;
        static Mesh _structureCross;
        static Mesh _structureBottom;
        static Mesh _crater;

        public static Mesh Ship { get { Ensure(); return _ship; } }
        public static Mesh RockOre { get { Ensure(); return _rockOre; } }
        public static Mesh RockSmall { get { Ensure(); return _rockSmall; } }
        public static Mesh RockTallOre { get { Ensure(); return _rockTallOre; } }
        public static Mesh Rock { get { Ensure(); return _rock; } }
        public static Mesh Satellite { get { Ensure(); return _satellite; } }
        public static Mesh StructureCross { get { Ensure(); return _structureCross; } }
        public static Mesh StructureBottom { get { Ensure(); return _structureBottom; } }
        public static Mesh Crater { get { Ensure(); return _crater; } }

        static void Ensure()
        {
            if (!_ready) Initialize();
        }

        public static void Initialize()
        {
            if (_ready) return;
            _ready = true;

            _ship = LoadMesh("spaceCraft3");
            _rockOre = LoadMesh("rocksOre");
            _rockSmall = LoadMesh("rocksSmall");
            _rockTallOre = LoadMesh("rocksTallOre");
            _rock = LoadMesh("rocks");
            _satellite = LoadMesh("satelliteDishLarge");
            _structureCross = LoadMesh("metalStructureCross");
            _structureBottom = LoadMesh("metalStructureBottom");
            _crater = LoadMesh("craterLarge");

            var count = new[] { _ship, _rockOre, _rockSmall, _rockTallOre, _rock, _satellite, _structureCross, _structureBottom, _crater };
            var loaded = 0;
            foreach (var m in count) if (m != null) loaded++;
            Debug.Log($"[Art] Modelos Kenney: {loaded}/{count.Length} meshes");
        }

        static Mesh LoadMesh(string modelName)
        {
            var path = $"Art/Models/{modelName}";
            foreach (var asset in Resources.LoadAll(path))
            {
                if (asset is Mesh mesh)
                    return mesh;
            }

            var prefab = Resources.Load<GameObject>(path);
            if (prefab != null)
            {
                var mf = prefab.GetComponentInChildren<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                    return mf.sharedMesh;
            }

            return null;
        }

        public static GameObject CreateMeshPart(Transform parent, string name, Mesh mesh, Material material,
            Vector3 localPos, Vector3 localScale, Quaternion? localRot = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            go.transform.localRotation = localRot ?? Quaternion.identity;

            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = material;
            return go;
        }
    }
}
