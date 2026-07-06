using UnityEngine;

namespace RedShift.Visual
{
    public static class ProceduralMeshes
    {
        public static Mesh CreateShipHull()
        {
            var mesh = new Mesh { name = "ShipHull" };

            Vector3[] verts =
            {
                new Vector3(0f, 0f, 1.6f),
                new Vector3(-0.9f, 0f, -1.2f),
                new Vector3(0.9f, 0f, -1.2f),
                new Vector3(0f, 0.35f, -0.2f),
                new Vector3(-1.1f, 0f, 0.2f),
                new Vector3(1.1f, 0f, 0.2f),
                new Vector3(0f, -0.25f, -0.1f)
            };

            int[] tris =
            {
                0, 4, 5,
                0, 5, 3,
                0, 3, 4,
                3, 5, 1,
                3, 1, 6,
                3, 6, 4,
                4, 6, 2,
                4, 2, 1,
                5, 2, 6,
                5, 6, 1,
                1, 2, 6,
                0, 1, 5
            };

            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateRockChunk(int seed)
        {
            var rng = new System.Random(seed);
            var mesh = new Mesh { name = "RockChunk" };
            var verts = new Vector3[8];
            for (int i = 0; i < verts.Length; i++)
            {
                float u = (float)rng.NextDouble();
                float v = (float)rng.NextDouble();
                float theta = 2f * Mathf.PI * u;
                float phi = Mathf.Acos(2f * v - 1f);
                var dir = new Vector3(
                    Mathf.Sin(phi) * Mathf.Cos(theta),
                    Mathf.Cos(phi),
                    Mathf.Sin(phi) * Mathf.Sin(theta));
                float r = 0.6f + (float)rng.NextDouble() * 0.5f;
                verts[i] = dir * r;
            }

            int[] tris =
            {
                0,1,2, 0,2,3,
                4,6,5, 4,7,6,
                0,4,5, 0,5,1,
                1,5,6, 1,6,2,
                2,6,7, 2,7,3,
                3,7,4, 3,4,0
            };

            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
