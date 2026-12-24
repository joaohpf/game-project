using Game.Effects;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Vida no quintal: bandeirinhas e pano ao vento (balanço barato, WindSway), garrafas e copos largados pelo uso e as
    /// vasilhas da cachorra.
    /// </summary>
    public static class Loc01YardLifeBuilder
    {
        public const string BuntingName = "Bandeirinhas", BowlsName = "VasilhasDaBela";

        public static void Build(Transform yard, Loc01YardMaterials y)
        {
            Bunting(yard);
            Bowls(yard, y);
            var loose = Loc01Util.Group("GarrafasECopos", yard);
            var counter = yard.Find(Loc01BarbecueBuilder.CounterName);
            foreach (var (x, gz) in new[] { (-0.8f, -0.2f), (-0.68f, -0.24f) })
                Loc01YardTableBuilder.Bottle(counter, "Cerveja", P.G(x, 0.91f, gz), 0.03f, 0.24f, y.Beer, y.CapRed);
            Loc01TableFood.Glass(counter, P.G(0.44f, 0.91f, 0.22f), y, 0.04f, y.Beer);
            // no chão, ao pé das cadeiras de onde alguém levantou
            Loc01YardTableBuilder.Bottle(loose, "Cerveja", P.G(6.05f, 0.015f, -0.6f), 0.03f, 0.24f, y.Beer, y.CapRed);
            Loc01YardTableBuilder.Bottle(loose, "Cerveja", P.G(8.85f, 0.015f, 2.1f), 0.03f, 0.24f, y.Beer, y.CapRed);
            // em cima da caixa de som, para quem está em pé
            Loc01TableFood.Glass(loose, P.G(11.08f, 0.81f, 2.46f), y, 0.04f, y.Beer);
            Loc01Finish.DropSmallShadows(loose);
            Loc01Finish.DropSmallShadows(yard.Find(BowlsName));
        }

        /// <summary>Água e ração no chão, ao lado da Bela (sem colisor: não atrapalha o passo).</summary>
        static void Bowls(Transform yard, Loc01YardMaterials y)
        {
            var g = P.At(yard, BowlsName, 12.15f, 0.015f, 1.45f);
            Bowl(g, "Agua", -0.14f, y.CoolerLid, y.Glass);
            Bowl(g, "Racao", 0.14f, y.CapRed, y.Clay);
        }

        static void Bowl(Transform parent, string name, float z, Material body, Material content)
        {
            Loc01Loft.Ring C(float r, float height) => new Loc01Loft.Ring(r, r, height);
            var at = new Vector3(0f, 0f, z);
            Loc01Loft.Place("Vasilha" + name, parent, at, body, "Vasilha", () => Loc01Loft.Rings(24,
                C(0f, 0f), C(0.115f, 0f), C(0.115f, 0f), C(0.092f, 0.06f), C(0.078f, 0.062f), C(0.07f, 0.022f), C(0f, 0.022f)));
            Loc01Loft.Place(name, parent, at + Vector3.up * 0.02f, content, "Conteudo", () => Loc01Loft.Rings(16,
                C(0.074f, 0f), C(0.055f, 0.022f), C(0f, 0.026f)));
        }

        /// <summary>Fio da parede da casa ao muro norte, com bandeirinhas de três cores que balançam cada uma no seu tempo.</summary>
        static void Bunting(Transform yard)
        {
            var g = Loc01Util.Group(BuntingName, yard);
            var a = new Vector3(Loc01Plan.EastX + 0.25f, 2.8f, 0.6f);
            var b = new Vector3(8.6f, 2.32f, 4.75f);
            const float sag = 0.28f;
            const int count = 24;
            var wire = new GameObject("FioBandeiras").AddComponent<LineRenderer>();
            wire.transform.SetParent(g, false);
            wire.useWorldSpace = false;
            wire.positionCount = count;
            for (int i = 0; i < count; i++) wire.SetPosition(i, Loc01YardScenery.WirePoint(a, b, sag, i / (count - 1f)));
            wire.widthMultiplier = 0.01f;
            wire.sharedMaterial = Loc01Materials.Plain("M_Quintal_Fio", new Color(0.03f, 0.03f, 0.03f), 0.2f);
            wire.shadowCastingMode = ShadowCastingMode.Off;

            var colors = new[] { new Color(0.9f, 0.2f, 0.16f), new Color(0.98f, 0.76f, 0.15f), new Color(0.14f, 0.52f, 0.36f) };
            var along = Quaternion.LookRotation(Vector3.Cross(b - a, Vector3.up));
            for (int i = 0; i < count; i++)
            {
                var mat = Loc01Materials.Plain("M_Quintal_Bandeira" + (i % 3 + 1), colors[i % 3], 0.1f);
                var flag = Loc01Loft.Place("Bandeira", g, Loc01YardScenery.WirePoint(a, b, sag, (i + 0.5f) / count), mat, "Bandeira", Flag);
                flag.transform.localRotation = along;
                flag.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                Sway(flag, 9f, 1.7f, i * 0.8f);
            }
        }

        /// <summary>Triângulo de papel com a barriga do vento, visto dos dois lados; origem no fio.</summary>
        static Mesh Flag()
        {
            var p = new Vector3[5, 5];
            for (int j = 0; j < 5; j++)
                for (int i = 0; i < 5; i++)
                {
                    float t = j / 4f, u = i / 4f - 0.5f;
                    p[i, j] = new Vector3(u * 0.17f * (1f - t * 0.96f), -0.19f * t, 0.018f * Mathf.Sin(t * 3.4f + u * 2f) * t);
                }
            var mesh = new Loc01Loft.Builder();
            mesh.Grid(p, 0.002f, true);
            return mesh.ToMesh();
        }

        /// <summary>Pano de prato dobrado por cima do fio, balançando.</summary>
        public static void DishCloth(Transform parent, Vector3 wire, Loc01YardMaterials y)
        {
            var cloth = Loc01Loft.Place("PanoDePrato", parent, wire, y.Checker, "PanoDePrato",
                () => Loc01Cloth.Hanging(0.46f, 0.62f, 0.26f, 0.014f, 2f, 0.008f, 0.04f, 0.08f, 0.006f, 1.1f));
            Sway(cloth, 4f, 1.2f, 0.5f);
        }

        static void Sway(GameObject go, float amplitude, float speed, float phase)
        {
            var so = new SerializedObject(go.AddComponent<WindSway>());
            so.FindProperty("amplitude").floatValue = amplitude;
            so.FindProperty("speed").floatValue = speed;
            so.FindProperty("phase").floatValue = phase;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
