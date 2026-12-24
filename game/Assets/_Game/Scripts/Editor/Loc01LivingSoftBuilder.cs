using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>Tecidos da sala: tapete com borda e franja, manta do sofá e o cabideiro com casaco e boné.</summary>
    public static class Loc01LivingSoftBuilder
    {
        public static void Rug(Transform moveis, Loc01Materials m)
        {
            const float w = Loc01Plan.RugWidth, d = Loc01Plan.RugDepth;
            var g = P.At(moveis, Loc01LivingBuilder.RugName, Loc01Plan.CoffeeTableX - 0.1f, 0f, Loc01Plan.CoffeeTableZ - 0.2f);
            Loc01Loft.Place("Pano", g, Vector3.zero, m.RugLiving, "Tapete", () => Weave(w - 0.05f, d - 0.05f));
            var binding = Loc01Materials.Cloth(Loc01Materials.Plain("M_Loc01_TapeteBorda", new Color(0.35f, 0.2f, 0.14f), 0.05f));
            Loc01Loft.Ring R(float inset, float y) => new Loc01Loft.Ring(w / 2f - inset, d / 2f - inset, y, 40f);
            Loc01Loft.Place("Borda", g, Vector3.zero, binding, "TapeteBorda", () => Loc01Loft.Rings(64, R(0f, 0.001f), R(0.004f, 0.014f), R(0.018f, 0.018f), R(0.035f, 0.012f)));
            var thread = Loc01Materials.Plain("M_Loc01_TapeteFranja", new Color(0.85f, 0.79f, 0.66f), 0.05f);
            Loc01Loft.Place("Franja", g, Vector3.zero, thread, "TapeteFranja", () => Fringe(w / 2f, d - 0.06f));
            Loc01Finish.DropSmallShadows(g, 0.025f); // tapete rente ao chão não precisa projetar sombra
            var box = P.Solid(g, 0f, 0.01f, 0f, w, 0.02f, d);
            box.isTrigger = true; // fino e sem bloquear: o Daniel pisa em cima
        }

        /// <summary>Pano do tapete, com ondulação mínima. UV em metros a partir do canto (a estampa cobre o tapete uma vez).</summary>
        static Mesh Weave(float w, float d)
        {
            const int nx = 26, nz = 20;
            var p = new Vector3[nx + 1, nz + 1];
            for (int j = 0; j <= nz; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float x = (i / (float)nx - 0.5f) * w, z = (j / (float)nz - 0.5f) * d;
                    p[i, j] = new Vector3(x, 0.014f + 0.004f * Mathf.Sin(x * 5.3f + z * 2.1f) * Mathf.Sin(z * 6.7f - x), z);
                }
            var mesh = new Loc01Loft.Builder();
            mesh.Grid(p);
            return mesh.ToMesh();
        }

        /// <summary>Fios soltos nas duas pontas (x = ±half), um pouco tortos.</summary>
        static Mesh Fringe(float half, float depth)
        {
            var mesh = new Loc01Loft.Builder();
            var rnd = new System.Random(41);
            int count = Mathf.RoundToInt(depth / 0.028f);
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i <= count; i++)
                {
                    float z = (i / (float)count - 0.5f) * depth, skew = ((float)rnd.NextDouble() - 0.5f) * 0.03f, length = 0.06f + (float)rnd.NextDouble() * 0.025f;
                    var p = new Vector3[2, 2];
                    for (int c = 0; c < 2; c++)
                    {
                        float across = (c - 0.5f) * 0.009f * side; // a ordem mantém a frente para cima nas duas pontas
                        p[c, 0] = new Vector3(side * half, 0.009f, z - across);
                        p[c, 1] = new Vector3(side * (half + length), 0.003f, z - across + skew);
                    }
                    mesh.Grid(p);
                }
            return mesh.ToMesh();
        }

        /// <summary>Manta no braço direito do assento, seguindo a curva do sofá (medida por raios na própria malha).</summary>
        public static void Throw(Transform moveis, Transform sofa, Loc01Materials m)
        {
            var origin = new Vector3(sofa.position.x + 0.5f, 0f, sofa.position.z);
            Loc01Loft.Place("MantaSofa", moveis, origin, m.Blanket, "MantaSofa2", () =>
            {
                var colliders = new System.Collections.Generic.List<MeshCollider>();
                foreach (var mf in sofa.GetComponentsInChildren<MeshFilter>())
                {
                    var c = mf.gameObject.AddComponent<MeshCollider>();
                    c.sharedMesh = mf.sharedMesh;
                    colliders.Add(c);
                }
                Physics.SyncTransforms();
                RaycastHit? Cast(Vector3 from, Vector3 dir)
                {
                    RaycastHit? best = null;
                    foreach (var c in colliders)
                        if (c.Raycast(new Ray(from, dir), out var hit, 2f) && (best == null || hit.distance < best.Value.distance)) best = hit;
                    return best;
                }
                var mesh = Loc01Cloth.Throw(0.42f, -0.17f, 0.25f, 0.007f,
                    (x, z) => Cast(origin + new Vector3(x, 0.62f, z), Vector3.down) is RaycastHit down && down.point.y > 0.3f ? down.point.y : (float?)null,
                    (x, y) => Cast(origin + new Vector3(x, y, 1f), Vector3.back)?.point.z - origin.z);
                foreach (var c in colliders) Object.DestroyImmediate(c);
                return mesh;
            });
        }

        /// <summary>Cabideiro de pé ao lado da porta leste (fora do vão), com um casaco e um boné.</summary>
        public static void CoatRack(Transform moveis, Loc01Materials m)
        {
            var g = P.At(moveis, Loc01LivingBuilder.CoatRackName, Loc01Plan.InEast - 0.3f, 0f, Loc01Plan.EastDoorWidth / 2f + 0.75f);
            P.Cyl(g, "Base", 0f, 0.02f, 0f, 0.2f, 0.04f, m.WoodDark);
            P.Cyl(g, "Haste", 0f, 0.9f, 0f, 0.025f, 1.8f, m.WoodDark);
            P.Cyl(g, "Topo", 0f, 1.82f, 0f, 0.05f, 0.05f, m.Gold);
            for (int i = 0; i < 4; i++)
            {
                var hook = P.GBox(g, "Gancho" + (i + 1), 0f, 1.7f, 0f, 0.2f, 0.025f, 0.025f, m.WoodDark);
                hook.transform.localRotation = Quaternion.Euler(0f, 90f * i + 45f, 0f);
                hook.transform.localPosition += hook.transform.right * 0.09f + Vector3.up * 0.04f * (i % 2);
            }
            var cloth = Loc01Materials.Cloth(Loc01Materials.Plain("M_Loc01_Casaco", new Color(0.24f, 0.29f, 0.38f), 0.05f));
            var coat = Loc01Loft.Place("Casaco", g, new Vector3(-0.115f, 1.74f, -0.115f), cloth, "Casaco", Loc01Garments.Coat);
            coat.transform.localRotation = Quaternion.Euler(0f, 225f, 0f); // costas para a haste

            var red = Loc01Materials.Cloth(Loc01Materials.Plain("M_Loc01_Bone", new Color(0.62f, 0.16f, 0.13f), 0.05f));
            var cap = Loc01Util.Group("Bone", g);
            cap.localPosition = new Vector3(0.14f, 1.69f, -0.14f);
            cap.localRotation = Quaternion.Euler(0f, 135f, 0f) * Quaternion.Euler(72f, 0f, 0f); // pendurado pela nuca
            Loc01Loft.Place("Copa", cap, Vector3.zero, red, "BoneCopa", () => Loc01Loft.Rings(20,
                new Loc01Loft.Ring(0f, 0f, 0f), new Loc01Loft.Ring(0.082f, 0.088f, 0f), new Loc01Loft.Ring(0.082f, 0.088f, 0f),
                new Loc01Loft.Ring(0.078f, 0.084f, 0.035f), new Loc01Loft.Ring(0.052f, 0.056f, 0.065f), new Loc01Loft.Ring(0f, 0f, 0.078f)));
            Loc01Loft.Place("Aba", cap, new Vector3(0f, 0f, 0.1f), red, "BoneAba", () => Loc01Loft.Rings(16,
                new Loc01Loft.Ring(0f, 0f, 0f), new Loc01Loft.Ring(0.062f, 0.055f, 0f), new Loc01Loft.Ring(0.062f, 0.055f, 0.008f), new Loc01Loft.Ring(0f, 0f, 0.008f)));
            P.Collider(g, 0f, 0.9f, 0f, 0.4f, 1.8f, 0.4f);
        }
    }
}
