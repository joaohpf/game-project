using UnityEngine;
using F = Game.Editor.Loc01Foliage;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Vida do exterior: tufos de grama e flores (cards recortados em malhas únicas) em volta da casa e junto aos muros, canteiros com plantas,
    /// trepadeira no muro norte e vasos de temperos perto da bancada. Tudo leve: 4 malhas de folhagem + poucos objetos sólidos.
    /// </summary>
    public static class Loc01GardenBuilder
    {
        public const string GardenName = "Jardim";
        public const string TuftsName = "TufosDeGrama";
        public const string FlowersName = "Flores";
        public const string VineName = "Trepadeira";
        public const string BedName = "Canteiro";
        public const string HerbName = "VasoTempero";

        /// <summary>Onde NÃO pode nascer folhagem: piso interno da casa, cimento do quintal, calçada/rua, caminho da porta da frente e muros.</summary>
        public static bool Blocked(float x, float z)
        {
            if (x > Loc01Plan.WestX - 0.5f && x < Loc01Plan.EastX + 0.5f && z > Loc01Plan.FrontZ - 0.5f && z < Loc01Plan.BackZ + 0.5f) return true; // casa
            if (x >= 2.0f && x <= 16.5f && z > -5.2f && z < 5.3f && z > Loc01YardBuilder.ConcreteSouthEdgeZ(Mathf.Clamp(x, 2.1f, 16.3f)) - 0.15f) return true; // cimento
            if (x > 15.7f && x < 16.6f && z > -5.3f && z < 5.3f) return true;                        // muro leste e portão
            if (z < -7.6f) return true;                                                                // calçada e rua
            if (Mathf.Abs(x - Loc01Plan.FrontDoorX) < 1.3f && z < Loc01Plan.FrontZ - 0.2f) return true;   // caminho da porta
            return false;
        }

        public static void Build(Transform root, Loc01Materials house, Loc01YardMaterials y)
        {
            var g = Loc01Util.Group(GardenName, root);
            var rng = new System.Random(2026);
            Scatter(g, rng);
            Beds(g, house, y, rng);
            Vines(g, rng);
            Herbs(g, y);
        }

        // ---------- Grama e flores ----------

        static void Scatter(Transform g, System.Random rng)
        {
            var tufts = new F.CardBatch();
            var flowers = new F.CardBatch();
            // x0, x1, z0, z1, quantidade de tufos, quantidade de flores
            var areas = new[]
            {
                (2.6f, 15.4f, -4.7f, -2.5f, 60, 14),    // faixa de grama do quintal, junto ao muro sul
                (-12.6f, 2.8f, -8.0f, Loc01Plan.FrontZ - 0.5f, 90, 40),   // frente da casa
                (-16f, Loc01Plan.WestX - 0.6f, -8.0f, 8.0f, 90, 20),    // lateral oeste
                (-12.6f, 17f, Loc01Plan.BackZ + 0.6f, 8.0f, 150, 36),     // atrás da casa e dos muros do norte
                (16.8f, 20f, -8.0f, 8.0f, 60, 12)       // depois do portão
            };
            foreach (var (x0, x1, z0, z1, nt, nf) in areas)
            {
                for (int i = 0, placed = 0; placed < nt && i < nt * 6; i++)
                {
                    float x = F.Range(rng, x0, x1), z = F.Range(rng, z0, z1);
                    if (Blocked(x, z)) continue;
                    placed++;
                    float w = F.Range(rng, 0.55f, 1.0f);
                    tufts.Cross(new Vector3(x, 0f, z), w, w * 0.55f, F.Range(rng, 0f, 180f), F.Cell(rng.Next(0, 4), 2, 2));
                }
                for (int i = 0, placed = 0; placed < nf && i < nf * 6; i++)
                {
                    // Flores em grupinhos de 3 a 5
                    float cx = F.Range(rng, x0, x1), cz = F.Range(rng, z0, z1);
                    int cell = rng.Next(0, 4), n = rng.Next(3, 6);
                    for (int k = 0; k < n && placed < nf; k++)
                    {
                        float x = cx + F.Range(rng, -0.4f, 0.4f), z = cz + F.Range(rng, -0.4f, 0.4f);
                        if (Blocked(x, z)) continue;
                        placed++;
                        float s = F.Range(rng, 0.28f, 0.45f);
                        flowers.Cross(new Vector3(x, 0f, z), s, s, F.Range(rng, 0f, 180f), F.Cell(rng.Next(0, 5) == 0 ? rng.Next(0, 4) : cell, 2, 2));
                    }
                }
            }
            tufts.Spawn(g, TuftsName, F.Cutout("M_Folhagem_Tufos", "tufos_grama.png", new Color(0.82f, 0.95f, 0.7f)));
            flowers.Spawn(g, FlowersName, F.Cutout("M_Folhagem_Flores", "flores.png", Color.white));
        }

        // ---------- Canteiros ----------

        static void Beds(Transform g, Loc01Materials house, Loc01YardMaterials y, System.Random rng)
        {
            var soil = Loc01Materials.Plain("M_Quintal_Terra", new Color(0.24f, 0.15f, 0.1f), 0.05f);
            Bed(g, y, soil, rng, "CanteiroSul", new Vector3(10.0f, 0f, -4.25f), 3.0f, 0.8f);
            Bed(g, y, soil, rng, "CanteiroCasa", new Vector3(2.7f, 0f, 3.3f), 0.7f, 2.6f);
        }

        /// <summary>Canteiro de tijolo aparente com terra, samambaias, flores e tufos. Colisão numa caixa só.</summary>
        static void Bed(Transform g, Loc01YardMaterials y, Material soil, System.Random rng, string name, Vector3 c, float sx, float sz)
        {
            var bed = P.At(g, name, c.x, 0f, c.z);
            P.Solid(bed, 0f, 0.15f, 0f, sx, 0.3f, sz);
            const float t = 0.1f, h = 0.28f;
            Loc01Util.Box("BordaN", bed, new Vector3(0f, h / 2f, sz / 2f - t / 2f), new Vector3(sx, h, t), y.Brick);
            Loc01Util.Box("BordaS", bed, new Vector3(0f, h / 2f, -sz / 2f + t / 2f), new Vector3(sx, h, t), y.Brick);
            Loc01Util.Box("BordaL", bed, new Vector3(sx / 2f - t / 2f, h / 2f, 0f), new Vector3(t, h, sz - 2f * t), y.Brick);
            Loc01Util.Box("BordaO", bed, new Vector3(-sx / 2f + t / 2f, h / 2f, 0f), new Vector3(t, h, sz - 2f * t), y.Brick);
            Loc01Util.Box("Terra", bed, new Vector3(0f, h - 0.04f, 0f), new Vector3(sx - 2f * t, 0.1f, sz - 2f * t), soil, false, false);

            var ferns = new F.CardBatch(); var flowers = new F.CardBatch(); var grass = new F.CardBatch();
            int n = Mathf.RoundToInt(sx * sz * 7f);
            for (int i = 0; i < n; i++)
            {
                var p = c + new Vector3(F.Range(rng, -sx / 2f + 0.15f, sx / 2f - 0.15f), h - 0.05f, F.Range(rng, -sz / 2f + 0.15f, sz / 2f - 0.15f));
                int kind = rng.Next(0, 5);
                if (kind == 0) ferns.Standing(p, 0.5f, F.Range(rng, 0.7f, 1.0f), F.Range(rng, 0f, 360f), F.Cell(rng.Next(0, 2), 2, 1), F.Range(rng, -12f, 12f));
                else if (kind <= 2) { float s = F.Range(rng, 0.35f, 0.55f); flowers.Cross(p, s, s, F.Range(rng, 0f, 180f), F.Cell(rng.Next(0, 4), 2, 2)); }
                else { float w = F.Range(rng, 0.5f, 0.8f); grass.Cross(p, w, w * 0.55f, F.Range(rng, 0f, 180f), F.Cell(rng.Next(0, 4), 2, 2)); }
            }
            var parent = Loc01Util.Group("Plantas", bed);
            parent.position = Vector3.zero; // lotes em coordenadas do mundo (centro já aplicado nos pontos)
            ferns.Spawn(parent, "Samambaias", F.Cutout("M_Folhagem_Samambaia", "samambaia.png", new Color(0.9f, 1f, 0.85f)));
            flowers.Spawn(parent, "Flores", F.Cutout("M_Folhagem_Flores", "flores.png", Color.white));
            grass.Spawn(parent, "Tufos", F.Cutout("M_Folhagem_Tufos", "tufos_grama.png", new Color(0.82f, 0.95f, 0.7f)));
        }

        // ---------- Trepadeira no muro norte (face do quintal em z = 4,85) ----------

        static void Vines(Transform g, System.Random rng)
        {
            var vine = new F.CardBatch();
            foreach (var (x0, x1) in new[] { (3.1f, 6.2f), (10.0f, 11.5f) })
            {
                int stems = Mathf.RoundToInt((x1 - x0) * 2.2f);
                for (int s = 0; s < stems; s++)
                {
                    float x = F.Range(rng, x0, x1), maxH = F.Range(rng, 1.0f, 2.0f), phase = F.Range(rng, 0f, 6f);
                    for (float hgt = 0.1f; hgt < maxH; hgt += F.Range(rng, 0.07f, 0.13f))
                    {
                        float wob = Mathf.Sin(hgt * 3f + phase) * 0.18f;
                        float size = F.Range(rng, 0.16f, 0.27f);
                        var p = new Vector3(x + wob + F.Range(rng, -0.12f, 0.12f), hgt, 4.81f - F.Range(rng, 0f, 0.05f));
                        vine.Standing(p - Vector3.up * size / 2f, size, size, 180f + F.Range(rng, -35f, 35f), F.Cell(rng.Next(0, 4), 4, 1), F.Range(rng, -20f, 25f), rng.Next(0, 2) == 0);
                    }
                }
            }
            vine.Spawn(g, VineName, F.Cutout("M_Folhagem_Trepadeira", "trepadeira.png", Color.white), true);
        }

        // ---------- Temperos ao lado da bancada ----------

        static void Herbs(Transform g, Loc01YardMaterials y)
        {
            var rng = new System.Random(77);
            var herbs = new F.CardBatch();
            for (int i = 0; i < 3; i++)
            {
                var pos = new Vector3(15.55f, 0f, 2.1f + i * 0.5f);
                var pot = Loc01Props.Place("planter_pot_clay", g, HerbName + (i + 1), pos, 25f * i, 0.26f);
                P.Solid(pot, 0f, 0.13f, 0f, 0.3f, 0.26f, 0.3f);
                for (int k = 0; k < 3; k++)
                {
                    float w = F.Range(rng, 0.3f, 0.42f);
                    herbs.Cross(pos + new Vector3(F.Range(rng, -0.06f, 0.06f), 0.22f, F.Range(rng, -0.06f, 0.06f)), w, w * 0.9f, F.Range(rng, 0f, 180f), F.Cell(rng.Next(0, 4), 2, 2));
                }
            }
            herbs.Spawn(g, "Temperos", F.Cutout("M_Folhagem_Tempero", "tufos_grama.png", new Color(0.55f, 1f, 0.5f)));
            Loc01Props.Place("watering_can_metal_01", g, "Regador", new Vector3(15.5f, 0f, 1.45f), 200f, 0.25f);
        }
    }
}
