using System.Collections.Generic;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>Acabamento da casa e do quintal: as quinas chanfradas da cozinha nas caixas dos móveis, muros e portão.</summary>
    public static class Loc01Finish
    {
        public const float BevelRadius = 0.012f;
        // peças chatas coladas no chão ou na parede e os objetos examinados de perto ficam como estão
        static readonly string[] Skip = { "Tapete", "Azulejo", "Distintivo", "Celular", "Passadeira", "Capacho", "Livros" };

        public static void Apply(Transform moveis, IEnumerable<Transform> rooms)
        {
            Walk(moveis);
            foreach (var room in rooms) Walk(room);
        }

        // no quintal, peças finas (ripas, varetas, talheres) e as miudezas em pedaços ficam com o cubo simples
        static readonly string[] YardSkip = { "Carvao", "Grelha", "Ripa", "Diagonal", "Dobradica", "Tijolos", "Pedra", "Caido" };
        const float WallRadius = 0.02f, ThinSide = 0.04f, SmallSize = 0.2f;

        /// <summary>Quinas nos móveis do churrasco, muros e portão; peça miúda deixa de projetar sombra (não se vê e custa um desenho).</summary>
        public static void ApplyYard(Transform yard)
        {
            foreach (var name in new[] { Loc01BarbecueBuilder.GrillName, Loc01BarbecueBuilder.CounterName, Loc01YardTableBuilder.TableName,
                Loc01YardTableBuilder.CoolerName, Loc01BarbecueToolsBuilder.CoalBagName })
            {
                var group = yard.Find(name);
                WalkYard(group, BevelRadius);
                DropSmallShadows(group);
            }
            foreach (var name in new[] { Loc01YardBuilder.YardWallNorthName, Loc01YardBuilder.YardWallSouthName, Loc01YardBuilder.YardWallEastNorthName,
                Loc01YardBuilder.YardWallEastSouthName, Loc01YardBuilder.YardWallHouseNorthName, Loc01YardBuilder.YardWallHouseSouthName, Loc01YardBuilder.GateName })
                WalkYard(yard.Find(name), WallRadius);
            foreach (var path in new[] { "/Carvao", "/Grelha", "/Lenha" }) Merge(yard.Find(Loc01BarbecueBuilder.GrillName + path));
            Merge(yard.Find(Loc01YardTableBuilder.CoolerName + "/" + Loc01TableSetBuilder.IceName));
        }

        /// <summary>Tira a sombra das peças menores que SmallSize e, se 'thin' &gt; 0, também dos filetes mais finos que ele.</summary>
        public static void DropSmallShadows(Transform group, float thin = 0f)
        {
            foreach (var r in group.GetComponentsInChildren<MeshRenderer>())
            {
                var s = r.bounds.size;
                if (Mathf.Max(s.x, s.y, s.z) < SmallSize || Mathf.Min(s.x, s.y, s.z) < thin) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        /// <summary>Junta os pedaços miúdos e parados de um grupo numa malha por material: um desenho no lugar de dezenas.</summary>
        static void Merge(Transform group)
        {
            var parts = new Dictionary<Material, List<CombineInstance>>();
            var shadows = new Dictionary<Material, UnityEngine.Rendering.ShadowCastingMode>();
            foreach (var mf in group.GetComponentsInChildren<MeshFilter>())
            {
                var renderer = mf.GetComponent<MeshRenderer>();
                var material = renderer.sharedMaterial;
                if (!parts.TryGetValue(material, out var list)) parts[material] = list = new List<CombineInstance>();
                list.Add(new CombineInstance { mesh = mf.sharedMesh, transform = group.worldToLocalMatrix * mf.transform.localToWorldMatrix });
                shadows[material] = renderer.shadowCastingMode;
            }
            for (int i = group.childCount - 1; i >= 0; i--) Object.DestroyImmediate(group.GetChild(i).gameObject);
            foreach (var pair in parts)
            {
                var mesh = new Mesh { name = group.name + "_" + pair.Key.name };
                mesh.CombineMeshes(pair.Value.ToArray());
                var go = new GameObject(mesh.name);
                go.transform.SetParent(group, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = pair.Key;
                renderer.shadowCastingMode = shadows[pair.Key];
            }
        }

        static void WalkYard(Transform t, float radius)
        {
            foreach (var prefix in YardSkip)
                if (t.name.StartsWith(prefix)) return;
            var mf = t.GetComponent<MeshFilter>();
            var size = t.lossyScale;
            if (mf != null && Loc01Bevel.IsBox(mf) && Mathf.Min(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z)) >= ThinSide)
                Loc01Bevel.Apply(t.gameObject, radius);
            foreach (Transform child in t) WalkYard(child, radius);
        }

        static void Walk(Transform t)
        {
            foreach (var prefix in Skip)
                if (t.name.StartsWith(prefix)) return;
            var mf = t.GetComponent<MeshFilter>();
            if (mf != null && Loc01Bevel.IsBox(mf)) Loc01Bevel.Apply(t.gameObject, BevelRadius);
            foreach (Transform child in t) Walk(child);
        }
    }
}
