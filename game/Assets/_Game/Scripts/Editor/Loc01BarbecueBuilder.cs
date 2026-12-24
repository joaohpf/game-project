using Game.Effects;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Churrasqueira de alvenaria (tijolo à vista com fuligem) e bancada com pia, copiadas do montar_churrasco.gd / malhas_churrasqueira.gd do Godot.
    /// Medidas locais no padrão do Godot (frente = +gz, fundo/muro = -gz; P.GBox inverte o Z). O usuário gostou desta churrasqueira: tem corpo, coifa
    /// inclinada, chaminé, lenha, carvão e brasa, grelha, espetos com carne, linguiças, fumaça (ParticleSystem leve) e luz de brasa piscando.
    /// </summary>
    public static class Loc01BarbecueBuilder
    {
        public const string GrillName = "Churrasqueira";
        public const string CounterName = "Bancada";
        public const string EmberLightName = "LuzBrasa";
        public const string ChimneyName = "ChamineChurrasqueira";

        public static void Build(Transform yard, Loc01Materials house, Loc01YardMaterials y)
        {
            BuildGrill(yard, house, y);
            BuildCounter(yard, house, y);
        }

        static void BuildGrill(Transform yard, Loc01Materials house, Loc01YardMaterials y)
        {
            var g = P.Furniture(yard, GrillName, 13f, -4.4f);
            P.Collider(g, 0f, 0.5f, 0f, 1.9f, 1f, 0.9f);
            var body = Loc01Util.Group("Corpo", g);
            foreach (float s in new[] { -1f, 1f })
            {
                P.GBox(body, "Pedestal", s * 0.75f, 0.44f, 0f, 0.4f, 0.88f, 0.9f, y.Brick);
                P.GBox(body, "ParedeLateral", s * 0.875f, 1.13f, 0f, 0.15f, 0.34f, 0.9f, y.BrickSoot);
                P.GBox(body, "BordaLateral", s * 0.975f, 1.43f, 0f, 0.08f, 0.08f, 0.9f, y.ConcreteCap);
            }
            P.GBox(body, "SobreBoca", 0f, 0.73f, 0f, 1.1f, 0.3f, 0.9f, y.Brick);
            P.GBox(body, "ParedeFundo", 0f, 1.21f, -0.375f, 1.9f, 0.5f, 0.15f, y.BrickSoot);
            P.GBox(body, "ViaFrente", 0f, 1.02f, 0.39f, 1.6f, 0.12f, 0.12f, y.Brick);
            P.GBox(body, "BordaFrente", 0f, 1.43f, 0.45f, 2.0f, 0.08f, 0.08f, y.ConcreteCap);
            P.GBox(body, "Tampo", 0f, 0.92f, 0f, 2.0f, 0.08f, 0.9f, y.ConcreteCap);
            // Boca da lenha: fundo e chão escuros
            P.GBox(body, "FundoBoca", 0f, 0.29f, -0.36f, 1.1f, 0.58f, 0.06f, y.SteelBlack);
            P.GBox(body, "ChaoBoca", 0f, 0.005f, 0f, 1.1f, 0.01f, 0.9f, y.SteelBlack);
            BuildHood(body, y);
            BuildChimney(g, y);
            BuildLogs(g, y);
            BuildCoals(g, y);
            BuildGrate(g, y);
            BuildSkewers(g, y);
            BuildBurnMarks(g);
            BuildSmokeAndLight(g, y);
        }

        /// <summary>Coifa inclinada: frente e duas laterais (quadriláteros). Fecha o topo da fumaça e liga na chaminé.</summary>
        static void BuildHood(Transform body, Loc01YardMaterials y)
        {
            var verts = new System.Collections.Generic.List<Vector3>();
            var uv = new System.Collections.Generic.List<Vector2>();
            var tris = new System.Collections.Generic.List<int>();
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 hint)
            {
                a = P.G(a.x, a.y, a.z); b = P.G(b.x, b.y, b.z); c = P.G(c.x, c.y, c.z); d = P.G(d.x, d.y, d.z);
                int i = verts.Count;
                verts.AddRange(new[] { a, b, c, d });
                foreach (var v in new[] { a, b, c, d }) uv.Add(Mathf.Abs(hint.x) > 0.5f ? new Vector2(v.z, v.y) : new Vector2(v.x, v.y));
                bool flip = Vector3.Dot(Vector3.Cross(b - a, c - a), P.G(hint.x, hint.y, hint.z)) < 0f;
                tris.AddRange(flip ? new[] { i, i + 2, i + 1, i, i + 3, i + 2 } : new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }
            Quad(new Vector3(-0.95f, 1.46f, 0.45f), new Vector3(0.95f, 1.46f, 0.45f), new Vector3(0.31f, 2.32f, -0.07f), new Vector3(-0.31f, 2.32f, -0.07f), new Vector3(0f, 0.4f, 1f));
            Quad(new Vector3(-0.95f, 1.46f, -0.45f), new Vector3(-0.95f, 1.46f, 0.45f), new Vector3(-0.31f, 2.32f, -0.07f), new Vector3(-0.31f, 2.32f, -0.45f), new Vector3(-1f, 0.3f, 0f));
            Quad(new Vector3(0.95f, 1.46f, -0.45f), new Vector3(0.95f, 1.46f, 0.45f), new Vector3(0.31f, 2.32f, -0.07f), new Vector3(0.31f, 2.32f, -0.45f), new Vector3(1f, 0.3f, 0f));
            var mesh = new Mesh { name = "CoifaChurrasqueira" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals(); mesh.RecalculateTangents();
            var go = new GameObject("Coifa");
            go.transform.SetParent(body, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = y.BrickSoot;
        }

        static void BuildChimney(Transform g, Loc01YardMaterials y)
        {
            var c = Loc01Util.Group(ChimneyName, g);
            P.GBox(c, "Fuste", 0f, 3.0f, -0.26f, 0.62f, 1.36f, 0.38f, y.BrickSoot);
            P.GBox(c, "Tampa", 0f, 3.73f, -0.21f, 0.84f, 0.07f, 0.5f, y.ConcreteCap);
            P.GBox(c, "TampaBase", 0f, 3.68f, -0.26f, 0.7f, 0.05f, 0.4f, y.ConcreteCap);
        }

        /// <summary>Oito toras na boca da churrasqueira (deitadas ao longo de x).</summary>
        static void BuildLogs(Transform g, Loc01YardMaterials y)
        {
            var logs = Loc01Util.Group("Lenha", g);
            var rng = new System.Random(6);
            var layout = new[] { (0.065f, -0.2f), (0.065f, -0.07f), (0.065f, 0.06f), (0.065f, 0.19f), (0.175f, -0.14f), (0.175f, 0f), (0.175f, 0.14f), (0.27f, -0.06f) };
            foreach (var (yy, gz) in layout)
            {
                float r = 0.045f + (float)rng.NextDouble() * 0.015f;
                float len = 0.72f + (float)rng.NextDouble() * 0.2f;
                var log = P.Cyl(logs, "Tora", 0f, yy, gz, r, len, y.WoodPole);
                log.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }

        /// <summary>Cama de brasa (incandescente) coberta por pedaços de carvão apagados e em brasa.</summary>
        static void BuildCoals(Transform g, Loc01YardMaterials y)
        {
            var coals = Loc01Util.Group("Carvao", g);
            coals.localPosition = new Vector3(0f, 0.96f, -0.03f);
            Loc01Util.Box("CamaDeBrasa", coals, new Vector3(0f, 0.03f, 0f), new Vector3(1.56f, 0.04f, 0.62f), y.Ember, false, false);
            var rng = new System.Random(404);
            for (int i = 0; i < 55; i++)
            {
                float x = (float)(rng.NextDouble() * 1.48 - 0.74), gz = (float)(rng.NextDouble() * 0.58 - 0.26);
                float heap = Mathf.Max((1f - Mathf.Pow(x / 0.78f, 2f)) * (1f - Mathf.Pow((gz - 0.03f) / 0.3f, 2f)), 0f);
                var piece = Loc01Util.Box("Pedaco", coals, new Vector3(x, 0.05f + heap * 0.045f, -gz), new Vector3(0.07f + (float)rng.NextDouble() * 0.05f, 0.05f, 0.07f), rng.NextDouble() < 0.42 ? y.Ember : y.Charcoal, false, false);
                piece.transform.localRotation = Quaternion.Euler((float)rng.NextDouble() * 40f, (float)rng.NextDouble() * 180f, (float)rng.NextDouble() * 40f);
            }
        }

        /// <summary>Grelha de barras finas, 21 varetas e dois travessões.</summary>
        static void BuildGrate(Transform g, Loc01YardMaterials y)
        {
            var grate = Loc01Util.Group("Grelha", g);
            grate.localPosition = P.G(0f, 1.31f, 0.05f);
            for (int i = 0; i < 21; i++)
                Loc01Util.Box("Vareta", grate, new Vector3(-0.85f + 0.085f * i, -0.005f, -0.05f), new Vector3(0.009f, 0.009f, 0.7f), y.SteelBlack, false, false);
            foreach (float gz in new[] { -0.28f, 0.38f })
                Loc01Util.Box("Travessao", grate, new Vector3(0f, -0.014f, -gz), new Vector3(1.8f, 0.02f, 0.02f), y.SteelBlack, false, false);
            foreach (float x in new[] { -0.9f, 0.9f })
                Loc01Util.Box("Lateral", grate, new Vector3(x, -0.03f, -0.05f), new Vector3(0.016f, 0.016f, 0.7f), y.SteelBlack, false, false);
        }

        /// <summary>Três espetos com 6 pedaços de carne cada (ao longo de x) e cinco linguiças na ponta da grelha.</summary>
        static void BuildSkewers(Transform g, Loc01YardMaterials y)
        {
            var rng = new System.Random(12);
            for (int i = 0; i < 3; i++)
            {
                float gz = 0.34f - 0.2f * i;
                var sk = Loc01Util.Group("Espeto" + (i + 1), g);
                sk.localPosition = P.G(0.04f, 1.313f, gz);
                Loc01Util.Box("Ferro", sk, new Vector3(0f, 0f, 0f), new Vector3(0.88f, 0.007f, 0.007f), y.Skewer, false, false);
                Loc01Util.Box("Cabo", sk, new Vector3(0.45f, 0f, 0f), new Vector3(0.16f, 0.024f, 0.024f), y.WoodPole, false, false);
                for (int k = 0; k < 6; k++)
                {
                    var meat = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    meat.name = "Carne";
                    Object.DestroyImmediate(meat.GetComponent<Collider>());
                    meat.transform.SetParent(sk, false);
                    meat.transform.localPosition = new Vector3(-0.34f + 0.07f * k, 0.018f, 0f);
                    meat.transform.localScale = new Vector3(0.056f, 0.06f, 0.064f) * (0.9f + (float)rng.NextDouble() * 0.25f);
                    meat.GetComponent<MeshRenderer>().sharedMaterial = y.Meat;
                }
            }
            float[] zs = { -0.2f, -0.08f, 0.04f, 0.16f, 0.28f };
            float[] turns = { 8f, -10f, 4f, -6f, 12f };
            for (int i = 0; i < 5; i++)
            {
                var s = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                s.name = "Linguica" + (i + 1);
                Object.DestroyImmediate(s.GetComponent<Collider>());
                s.transform.SetParent(g, false);
                s.transform.localPosition = P.G(0.62f, 1.3095f + 0.021f, zs[i]);
                s.transform.localRotation = Quaternion.Euler(0f, turns[i], 90f);
                s.transform.localScale = new Vector3(0.042f, 0.11f, 0.042f);
                s.GetComponent<MeshRenderer>().sharedMaterial = y.Sausage;
            }
        }

        /// <summary>Marcas da grelha nas linguiças e uma delas esquecida no fogo, quase preta.</summary>
        static void BuildBurnMarks(Transform g)
        {
            var burnt = Loc01Materials.Plain("M_Quintal_Queimado", new Color(0.07f, 0.035f, 0.02f), 0.25f);
            var charred = Loc01Materials.Single("M_Quintal_LinguicaQueimada", "linguica.png", new Color(0.3f, 0.2f, 0.16f), 0.5f, 0.3f);
            g.Find("Linguica3").GetComponent<MeshRenderer>().sharedMaterial = charred;
            var marks = Loc01Util.Group("MarcasDeQueimado", g);
            for (int i = 1; i <= 5; i++)
            {
                var sausage = g.Find("Linguica" + i);
                var along = sausage.localRotation * Vector3.up;
                for (int k = -1; k <= 1; k++)
                {
                    var mark = Loc01Util.Box("Marca", marks, sausage.localPosition + along * (0.055f * k) + Vector3.up * 0.0206f,
                        new Vector3(0.012f, 0.002f, 0.028f), burnt, false, false);
                    mark.transform.localRotation = Quaternion.Euler(0f, sausage.localEulerAngles.y + 28f, 0f);
                }
            }
        }

        static void BuildSmokeAndLight(Transform g, Loc01YardMaterials y)
        {
            Smoke(g, y, "Fumaca", P.G(0f, 1.4f, 0f), 38, 7f, new Vector2(0.55f, 0.95f), new Vector2(0.7f, 1.3f), 0.28f, new Vector3(0.9f, 0.3f, 0.1f));
            Smoke(g, y, "FumacaLeve", P.G(0f, 1.35f, 0.3f), 12, 4.5f, new Vector2(0.25f, 0.5f), new Vector2(0.5f, 0.9f), 0.1f, new Vector3(1.0f, 0.3f, 0.04f));
            var light = Loc01LightingBuilder.AddLight(g, EmberLightName, LightType.Point, Vector3.zero, Quaternion.identity, new Color(1f, 0.45f, 0.12f), 6f, 5f, 0f, true, UnityEngine.Rendering.Universal.UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow);
            light.transform.localPosition = P.G(0f, 1.3f, 0.25f);
            var flicker = light.gameObject.AddComponent<LightFlicker>();
            var so = new SerializedObject(flicker);
            so.FindProperty("baseIntensity").floatValue = 6f;
            so.FindProperty("amplitude").floatValue = 0.22f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Fumaça macia: poucas partículas grandes com textura de nuvem, giro aleatório, turbulência leve, crescendo e sumindo (alfa baixo) enquanto sobe.</summary>
        static void Smoke(Transform parent, Loc01YardMaterials y, string name, Vector3 pos, int count, float life, Vector2 speed, Vector2 size, float alpha, Vector3 box)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f); // o formato emite para +Z local: gira para emitir para cima
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = true; main.prewarm = true; main.duration = life;
            main.startLifetime = life;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.x, speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.maxParticles = count;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = count / life;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = box;
            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.45f, 1f, 1.9f));
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            var spin = ps.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.45f;
            noise.frequency = 0.35f;
            var color = ps.colorOverLifetime;
            color.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(alpha, 0.2f), new GradientAlphaKey(alpha * 0.6f, 0.75f), new GradientAlphaKey(0f, 1f) });
            color.color = grad;
            var force = ps.forceOverLifetime;
            force.enabled = true;
            force.space = ParticleSystemSimulationSpace.World;
            force.x = 0.22f; force.y = 0f; force.z = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = y.Smoke;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        // ---------- Bancada com pia ----------

        static void BuildCounter(Transform yard, Loc01Materials house, Loc01YardMaterials y)
        {
            var g = P.Furniture(yard, CounterName, 14.95f, -4.475f);
            P.Collider(g, 0f, 0.46f, 0f, 1.8f, 0.92f, 0.75f);
            P.GBox(g, "Corpo", 0f, 0.43f, 0f, 1.76f, 0.86f, 0.71f, y.Plaster);
            // Tampo de pedra com abertura para a pia (ox = -0,35; 0,5 x 0,4)
            const float ox = -0.35f, sw = 0.5f, sd = 0.4f, top = 0.89f, e = 0.04f, prof = 0.75f, larg = 1.8f;
            P.GBox(g, "TampoEsquerdo", (-larg / 2f + (ox - sw / 2f)) / 2f, top, 0f, ox - sw / 2f + larg / 2f, e, prof, y.Stone);
            float xr0 = ox + sw / 2f;
            P.GBox(g, "TampoDireito", (xr0 + larg / 2f) / 2f, top, 0f, larg / 2f - xr0, e, prof, y.Stone);
            P.GBox(g, "TampoFrente", ox, top, (prof / 2f + sd / 2f) / 2f, sw, e, prof / 2f - sd / 2f, y.Stone);
            P.GBox(g, "TampoFundo", ox, top, -(prof / 2f + sd / 2f) / 2f, sw, e, prof / 2f - sd / 2f, y.Stone);
            P.GBox(g, "CubaFundo", ox, 0.79f, 0f, sw, 0.012f, sd, y.Metal);
            foreach (float gz in new[] { sd / 2f, -sd / 2f }) P.GBox(g, "CubaParede", ox, 0.84f, gz, sw, 0.1f, 0.012f, y.Metal);
            foreach (float x in new[] { ox - sw / 2f, ox + sw / 2f }) P.GBox(g, "CubaParede", x, 0.84f, 0f, 0.012f, 0.1f, sd, y.Metal);
            // Torneira: haste e bico
            float tz = -sd / 2f - 0.04f;
            P.Cyl(g, "Torneira", ox, 1.0f, tz, 0.014f, 0.2f, y.Metal);
            P.GBox(g, "BicoTorneira", ox, 1.17f, tz + 0.09f, 0.022f, 0.022f, 0.18f, y.Metal);
            // Portas de moldura, no jeito da cozinha, no verde do portão
            var doors = new Loc01KitchenFinish.Materials { Door = y.GatePaint, Gap = y.Charcoal, Brass = y.Skewer };
            for (int i = 0; i < 2; i++)
                Loc01KitchenFinish.Door(g, doors, i + 1, xr0 + 0.25f + i * 0.5f, 0.43f, 0.48f, 0.68f, prof / 2f - 0.02f, i == 0 ? -1 : 1, 0.6f);
            // Em cima: tábua com limões e cebola, refrigerante
            var board = Loc01Props.Place("wooden_cutting_board", g, "TabuaDeCorte", P.G(0.62f, 0.91f, 0f), 8f, 0.03f);
            Loc01Props.Place("food_lime_01", board, "Limao1", new Vector3(-0.1f, 0.03f, 0f), 30f, 0.05f);
            Loc01Props.Place("food_lime_01", board, "Limao2", new Vector3(0.02f, 0.03f, 0.03f), 80f, 0.05f);
            Loc01Props.Place("yellow_onion", board, "Cebola", new Vector3(0.1f, 0.03f, -0.02f), 40f, 0.07f);
            Loc01YardTableBuilder.Bottle(g, "Refrigerante", P.G(-0.75f, 0.91f, 0.1f), 0.04f, 0.3f, y.Soda, y.CapRed);
            Loc01BarbecueToolsBuilder.Build(yard, g, house, y);
        }
    }
}
