using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Quintal (quintal.tscn do Godot, Z invertido): grama, muros de reboco com remendo de tijolo, pilares e portão de duas folhas,
    /// piso de cimento de borda irregular e manchas no chão. A área do churrasco, a mesa e o cenário ficam em builders próprios.
    /// Suposição: o muro sul (perto da câmera) tem só o visual baixo (0,6 m) para a câmera ver o quintal; a colisão é a do Godot (2,3 m).
    /// </summary>
    public static class Loc01YardBuilder
    {
        public const string YardName = "Quintal";
        public const string YardWallNorthName = "MuroNorte";
        public const string YardWallSouthName = "MuroSul";
        public const string YardWallEastNorthName = "MuroLesteNorte";
        public const string YardWallEastSouthName = "MuroLesteSul";
        public const string GateName = "Portao";
        public const string YardWallHouseNorthName = "MuroCasaNorte";
        public const string YardWallHouseSouthName = "MuroCasaSul";
        public const string FloorName = "PisoCimento";
        public const float WallThickness = 0.3f;
        public const float GateX = 16f;

        public static void Build(Transform root, Loc01Materials house)
        {
            var y = Loc01YardMaterials.Create(house);
            var ground = Loc01Util.Box("Grama", root, new Vector3(-2f, -0.115f, 0f), new Vector3(240f, 0.17f, 240f), house.Grass, true, false);
            ground.transform.localPosition = new Vector3(-2f, -0.115f, 0f);

            var yard = Loc01Util.Group(YardName, root);
            BuildWalls(yard, y);
            BuildGate(yard, y);
            BuildFloor(yard, y);
            BuildStains(yard, y);
            BuildContactShadows(yard, y);
            Loc01BarbecueBuilder.Build(yard, house, y);
            Loc01YardTableBuilder.Build(yard, house, y);
            Loc01YardScenery.Build(yard, house, y);
            Loc01Finish.ApplyYard(yard);
            Loc01GardenBuilder.Build(root, house, y);
            Loc01FrontYardBuilder.Build(root, house, y);
            Loc01NeighborhoodBuilder.Build(root, house, y);
        }

        // ---------- Muros ----------

        static void BuildWalls(Transform yard, Loc01YardMaterials y)
        {
            var pillars = new[] { 2.3f, 6.6f, 11.0f, 15.7f }; // x = 9,08 + pilares do Godot
            var north = Wall(yard, YardWallNorthName, 9.08f, 5f, 0f, 14.15f, Loc01Util.YardMuroHeight, pillars, y);
            Wall(yard, YardWallSouthName, 9.08f, -5f, 180f, 14.15f, 0.6f, null, y);
            Wall(yard, YardWallEastNorthName, GateX, 3.275f, 90f, 3.75f, Loc01Util.YardMuroHeight, new[] { 0f }, y);
            var eastSouth = Wall(yard, YardWallEastSouthName, GateX, -3.275f, 90f, 3.75f, Loc01Util.YardMuroHeight, new[] { 0f }, y);
            // A casa é mais curta que o quintal: fecha com muro os trechos entre os cantos dela e os muros norte e sul
            const float corner = Loc01Plan.BackZ + Loc01Plan.HalfWall, edge = 5f - WallThickness / 2f;
            Wall(yard, YardWallHouseNorthName, Loc01Plan.EastX, (corner + edge) / 2f, 90f, edge - corner, Loc01Util.YardMuroHeight, null, y);
            Wall(yard, YardWallHouseSouthName, Loc01Plan.EastX, -(corner + edge) / 2f, 90f, edge - corner, 0.6f, null, y);
            // Remendos de tijolo aparente onde o reboco caiu (face voltada para o quintal)
            BrickPatch(north, "RemendoTijolo", new Vector3(5.0f - 9.08f, 0.8f, -WallThickness / 2f), -2f, 0.8f, 0.5f, y);
            BrickPatch(eastSouth, "RemendoTijolo", new Vector3(-1.075f, 0.85f, -WallThickness / 2f), 3f, 0.7f, 0.55f, y);
        }

        /// <summary>
        /// Muro de reboco pintado: corpo, rodapé de concreto, pingadeira e pilares. O grupo gira em Y; a face do quintal fica em -Z local.
        /// A colisão tem sempre a altura cheia; o visual usa 'visualHeight'.
        /// </summary>
        static Transform Wall(Transform parent, string name, float x, float z, float yaw, float length, float visualHeight, float[] pillars, Loc01YardMaterials y)
        {
            var g = Loc01Prims.At(parent, name, x, 0f, z, yaw);
            float h = visualHeight, t = WallThickness;
            Loc01Prims.Solid(g, 0f, Loc01Util.YardMuroHeight / 2f, 0f, length, Loc01Util.YardMuroHeight, t);
            Loc01Util.Box("Corpo", g, new Vector3(0f, h / 2f, 0f), new Vector3(length, h, t), y.Plaster);
            Loc01Util.Box("Rodape", g, new Vector3(0f, 0.14f, 0f), new Vector3(length, 0.28f, t + 0.04f), y.ConcreteCap, false, false);
            Loc01Util.Box("Pingadeira", g, new Vector3(0f, h - 0.035f, 0f), new Vector3(length + 0.02f, 0.07f, t + 0.12f), y.ConcreteCap, false, false);
            if (pillars == null) return g;
            foreach (float p in pillars)
            {
                // Norte: x do mundo; leste: 0 = centro do trecho. Convertido para local (norte tem centro em x 9,08)
                float lx = Mathf.Abs(yaw) < 1f ? p - x : p;
                Loc01Util.Box("Pilar", g, new Vector3(lx, (h - 0.07f) / 2f, 0f), new Vector3(0.4f, h - 0.07f, t + 0.14f), y.Plaster);
                Loc01Util.Box("PilarTopo", g, new Vector3(lx, h - 0.09f, 0f), new Vector3(0.46f, 0.04f, t + 0.2f), y.ConcreteCap, false, false);
            }
            return g;
        }

        /// <summary>Remendo: tijolo à vista numa moldura de reboco claro, colado na face do muro. 'local' em coordenadas do muro; face em -Z local.</summary>
        static void BrickPatch(Transform wall, string name, Vector3 local, float tilt, float rx, float ry, Loc01YardMaterials y)
        {
            var g = Loc01Util.Group(name, wall);
            g.localPosition = local;
            g.localRotation = Quaternion.Euler(0f, 0f, tilt); // leve inclinação, para não parecer carimbo
            Loc01Util.Box("Moldura", g, new Vector3(0f, 0f, -0.007f), new Vector3(rx * 2.28f, ry * 2.28f, 0.014f), y.Plaster, false, false);
            Loc01Util.Box("Tijolos", g, new Vector3(0f, 0f, -0.02f), new Vector3(rx * 2f, ry * 2f, 0.03f), y.Brick, false, false);
        }

        // ---------- Portão ----------

        static void BuildGate(Transform yard, Loc01YardMaterials y)
        {
            var gate = Loc01Util.Group(GateName, yard);
            foreach (float s in new[] { -1f, 1f })
            {
                var pillar = Loc01Prims.At(gate, "PilarPortao" + (s < 0 ? "Sul" : "Norte"), GateX, 0f, 1.4f * s);
                Loc01Prims.Solid(pillar, 0f, 1.2f, 0f, 0.4f, 2.4f, 0.4f);
                Loc01Util.Box("Fuste", pillar, new Vector3(0f, 1.15f, 0f), new Vector3(0.4f, 2.3f, 0.4f), y.Plaster);
                Loc01Util.Box("Base", pillar, new Vector3(0f, 0.15f, 0f), new Vector3(0.46f, 0.3f, 0.46f), y.ConcreteCap, false, false);
                Loc01Util.Box("Capitel", pillar, new Vector3(0f, 2.34f, 0f), new Vector3(0.52f, 0.08f, 0.52f), y.ConcreteCap, false, false);
                Leaf(gate, "Folha" + (s < 0 ? "Sul" : "Norte"), 0.65f * s, y);
            }
        }

        /// <summary>Folha do portão (1,3 x 1,85 m): quadro de ferro, 9 ripas, diagonal e dobradiças, tinta verde. Colisão fina.</summary>
        static void Leaf(Transform gate, string name, float z, Loc01YardMaterials y)
        {
            const float w = 1.3f, hgt = 1.85f, e = 0.05f, low = 0.12f;
            var g = Loc01Prims.At(gate, name, GateX, 0f, z, 90f);
            Loc01Prims.Solid(g, 0f, hgt / 2f, 0f, w, hgt, 0.08f);
            var m = y.GatePaint;
            Loc01Util.Box("RailInferior", g, new Vector3(0f, low + e / 2f, 0f), new Vector3(w, e, 0.07f), m, false);
            Loc01Util.Box("RailSuperior", g, new Vector3(0f, hgt - e / 2f, 0f), new Vector3(w, e, 0.07f), m, false);
            foreach (float sx in new[] { -1f, 1f })
                Loc01Util.Box("Montante", g, new Vector3(sx * (w / 2f - e / 2f), (hgt + low) / 2f, 0f), new Vector3(e, hgt - low, 0.07f), m, false);
            float usable = hgt - low - 2f * e, step = usable / 9f;
            for (int i = 0; i < 9; i++)
                Loc01Util.Box("Ripa", g, new Vector3(0f, low + e + step * (i + 0.5f), 0f), new Vector3(w - 2f * e, step - 0.035f, 0.03f), m, false);
            var diag = Loc01Util.Box("Diagonal", g, new Vector3(0f, (hgt + low) / 2f, 0.045f), new Vector3(Mathf.Sqrt(usable * usable + w * w) - 0.2f, 0.05f, 0.025f), m, false);
            diag.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(usable, w - 2f * e) * Mathf.Rad2Deg);
            foreach (float yy in new[] { 0.35f, hgt - 0.3f })
                Loc01Util.Box("Dobradica", g, new Vector3(-w / 2f - 0.02f, yy + 0.06f, 0f), new Vector3(0.044f, 0.12f, 0.044f), y.SteelBlack, false, false);
        }

        // ---------- Piso de cimento ----------

        /// <summary>Borda sul do cimento (z da Unity) em x: curva do Godot (contorno_cimento), z do Godot invertido.</summary>
        public static float ConcreteSouthEdgeZ(float x)
        {
            float gz = 2.65f + 0.34f * Mathf.Sin(0.8f * x + 0.5f) + 0.24f * Mathf.Sin(2.1f * x + 1.3f);
            gz -= 1.05f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(10.8f, 13.6f, x));
            gz += 0.55f * Mathf.Exp(-Mathf.Pow((x - 7.2f) / 1.4f, 2f));
            gz += (Mathf.PerlinNoise(x * 3f, 7.3f) - 0.5f) * 0.24f;
            return -gz;
        }

        static void BuildFloor(Transform yard, Loc01YardMaterials y)
        {
            const float x0 = 2.1f, x1 = 16.3f, step = 0.11f, top = 0.015f, thick = 0.06f, northZ = 5f;
            int n = Mathf.CeilToInt((x1 - x0) / step);
            var verts = new System.Collections.Generic.List<Vector3>();
            var uv = new System.Collections.Generic.List<Vector2>();
            var tris = new System.Collections.Generic.List<int>();
            for (int i = 0; i <= n; i++)
            {
                float x = Mathf.Min(x0 + step * i, x1);
                float zs = ConcreteSouthEdgeZ(x);
                verts.Add(new Vector3(x, top, northZ)); verts.Add(new Vector3(x, top, zs));               // 4i, 4i+1: topo
                verts.Add(new Vector3(x, top, zs)); verts.Add(new Vector3(x, top - thick, zs));           // 4i+2, 4i+3: borda sul
                for (int k = 0; k < 4; k++) uv.Add(k < 2 ? new Vector2(x, verts[verts.Count - 4 + k].z) : new Vector2(x, verts[verts.Count - 4 + k].y));
                if (i == 0) continue;
                int a = 4 * (i - 1), b = 4 * i;
                tris.AddRange(new[] { a, a + 1, b, b, a + 1, b + 1 });         // topo, virado para cima
                tris.AddRange(new[] { a + 2, a + 3, b + 2, b + 2, a + 3, b + 3 }); // borda sul, virada para o sul
            }
            var mesh = new Mesh { name = "PisoCimento" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            // Se a ordem dos triângulos ficou ao contrário (normal do topo para baixo), inverte
            if (mesh.normals[0].y < 0f) { tris.Reverse(); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals(); mesh.RecalculateTangents(); }
            var go = new GameObject(FloorName);
            go.transform.SetParent(yard, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = y.Concrete;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        // ---------- Manchas no chão ----------

        static void BuildStains(Transform yard, Loc01YardMaterials y)
        {
            var g = Loc01Util.Group("Manchas", yard);
            // x, gz (Godot), largura, comprimento, giro, cor
            Stain(g, y.Stain("ManchaCinzas", new Color(0.55f, 0.52f, 0.5f, 0.85f)), "ManchaCinzas", 13f, -3.45f, 1.9f, 1.3f, 40f);
            Stain(g, y.Stain("ManchaGordura", new Color(0.12f, 0.09f, 0.06f, 0.8f)), "ManchaGordura", 9.4f, -1.1f, 1.1f, 0.9f, 50f);
            Stain(g, y.Stain("ManchaUmida", new Color(0.1f, 0.1f, 0.1f, 0.7f)), "ManchaUmida", 8.4f, -4.2f, 1.3f, 1.0f, 60f);
            Stain(g, y.Stain("ManchaFerrugem", new Color(0.4f, 0.2f, 0.1f, 0.8f)), "ManchaFerrugem", 4.6f, 0.6f, 1.0f, 1.4f, 50f);
        }

        /// <summary>Sombra macia sob a mesa e a churrasqueira e terra escura onde o cimento encontra a grama.</summary>
        static void BuildContactShadows(Transform yard, Loc01YardMaterials y)
        {
            var g = Loc01Util.Group("SombrasDeContato", yard);
            var shade = y.Stain("SombraDeContato", new Color(0.06f, 0.035f, 0.02f, 0.6f));
            Stain(g, shade, "SombraMesa", 7.5f, 0.5f, 3.9f, 2.1f, 0f);
            Stain(g, shade, "SombraChurrasqueira", 13f, -4.15f, 2.9f, 1.5f, 0f);
            Stain(g, shade, "SombraBancada", 14.95f, -4.2f, 2.4f, 1.2f, 0f);
            var soil = y.Stain("TerraDaBorda", new Color(0.2f, 0.17f, 0.07f, 0.55f));
            for (int i = 0; i < 11; i++)
            {
                float x = 4.6f + i * 0.75f;
                Stain(g, soil, "BordaCimento", x, -ConcreteSouthEdgeZ(x), 1.25f, 0.55f, 17f * (i % 3 - 1), 0.0005f * (i % 2));
            }
        }

        static void Stain(Transform parent, Material mat, string name, float x, float gz, float sx, float sz, float yaw, float lift = 0f)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(parent, false);
            q.transform.localPosition = new Vector3(x, 0.026f + lift, -gz);
            q.transform.localRotation = Quaternion.Euler(90f, yaw, 0f);
            q.transform.localScale = new Vector3(sx, sz, 1f);
            var mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }
    }
}
