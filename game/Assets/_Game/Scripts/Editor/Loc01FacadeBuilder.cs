using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Frente da casa (fachada.tscn do Godot): parede sul com janelas e porta (inteira e cortada) e telhado.
    /// O 2º andar fica no Loc01UpperBuilder. Medidas e posições copiadas, com Z invertido.
    /// </summary>
    public static class Loc01FacadeBuilder
    {
        public const string FrontWallName = "ParedeFrente";
        public const string FrontWallSouthName = "ParedeSul";
        public const string FrontCutName = "ParedeFrenteBaixa";
        public const string RoofName = "Telhado";
        public const float RoofSlopeDegrees = 21.1f; // asin(0,3601) do Godot

        public const float GableWidth = Loc01Plan.Depth - 0.2f, GableLength = Loc01Plan.Width - 0.2f;
        public const float GableHeight = GableWidth * 2.2f / 9.8f;

        public class Result
        {
            public GameObject FrontFull; // parede da frente inteira (some por dentro)
            public GameObject FrontCut;  // parede da frente cortada a 1 m (aparece por dentro)
            public GameObject Roof;
        }

        public static Result Build(Transform root, Loc01Materials m)
        {
            const float fz = Loc01Plan.FrontZ, cx = Loc01Plan.CenterX, dx = Loc01Plan.FrontDoorX;
            var front = Loc01Util.Group(FrontWallName, root);
            Loc01Util.Box(FrontWallSouthName, front, new Vector3(cx, 1.5f, fz), new Vector3(Loc01Plan.Width + 0.3f, 3f, 0.3f), m.Wall, true);
            Loc01Util.Box("RodapeSul", front, new Vector3(cx, 0.1f, fz + 0.2f), new Vector3(Loc01Plan.Width, 0.2f, 0.1f), m.Skirting, false, false);
            const float ww = Loc01Plan.FrontWindowWidth;
            var win = new Vector3(ww, 1.1f, 0.36f);
            var kitchenWin = new Vector3(Loc01Plan.KitchenWindowX, 1.55f, fz);
            var livingWin = new Vector3(Loc01Plan.LivingWindowX, 1.55f, fz);
            Loc01Util.Box("JanelaCozinha", front, kitchenWin, win, m.Glass, false, false);
            Loc01Util.Box("JanelaSala", front, livingWin, win, m.Glass, false, false);
            Loc01Util.Box("PortaDaFrente", front, new Vector3(dx, 1.1f, fz), new Vector3(Loc01Plan.FrontDoorWidth, 2.2f, 0.34f), m.Wood, false, false);
            Loc01Util.Box("MacanetaPorta", front, new Vector3(dx + 0.4f, 1.03f, fz - 0.2f), Vector3.one * 0.06f, m.Gold, false, false);
            // Caixilhos e cortinas por dentro (somem junto com a fachada quando o Daniel entra)
            Loc01DecorBuilder.Dress(front, kitchenWin, true, ww, 1.1f, m, m.Curtain);
            Loc01DecorBuilder.Dress(front, livingWin, true, ww, 1.1f, m, m.CurtainLiving);

            Loc01FrontYardBuilder.BuildPorchLamp(front, m); // presa na parede: some junto com ela (térreo)

            var cut = BuildCutFront(root, m);

            var roof = BuildRoof(root, m);

            return new Result { FrontFull = front.gameObject, FrontCut = cut.gameObject, Roof = roof.gameObject };
        }

        /// <summary>Telhado: oitões (prisma), duas águas e cumeeira, sempre com a mesma inclinação.</summary>
        static Transform BuildRoof(Transform root, Loc01Materials m)
        {
            const float cx = Loc01Plan.CenterX;
            var roof = Loc01Util.Group(RoofName, root);
            var gable = new GameObject("Frontao", typeof(MeshFilter), typeof(MeshRenderer));
            gable.transform.SetParent(roof, false);
            gable.transform.localPosition = new Vector3(cx, 6f + GableHeight / 2f, 0f);
            gable.GetComponent<MeshFilter>().sharedMesh = BuildGableMesh(GableWidth, GableHeight, GableLength);
            gable.GetComponent<MeshRenderer>().sharedMaterial = m.Wall;
            const float run = Loc01Plan.Depth / 2f + 0.7f; // projeção de cada água, com beiral
            float rad = RoofSlopeDegrees * Mathf.Deg2Rad;
            float ridge = 6f + GableHeight + 0.09f;
            var slab = new Vector3(Loc01Plan.Width + 0.8f, 0.16f, run / Mathf.Cos(rad));
            float y = ridge + 0.03f - run / 2f * Mathf.Tan(rad);
            var south = Loc01Util.Box("TelhaSul", roof, new Vector3(cx, y, -run / 2f), slab, m.Tile);
            south.transform.localRotation = Quaternion.Euler(-RoofSlopeDegrees, 0f, 0f);
            var north = Loc01Util.Box("TelhaNorte", roof, new Vector3(cx, y, run / 2f), slab, m.Tile);
            north.transform.localRotation = Quaternion.Euler(RoofSlopeDegrees, 0f, 0f);
            Loc01Util.Box("Cumeeira", roof, new Vector3(cx, ridge, 0f), new Vector3(Loc01Plan.Width + 0.8f, 0.18f, 0.4f), m.Tile);
            return roof;
        }

        /// <summary>
        /// Parede da frente cortada a 1 m (a altura do peitoril das janelas): o mesmo reboco, rodapé, tampa mais escura,
        /// folha da porta cortada no vão e peitoris das janelas.
        /// </summary>
        static Transform BuildCutFront(Transform root, Loc01Materials m)
        {
            const float fz = Loc01Plan.FrontZ, dx = Loc01Plan.FrontDoorX, dw = Loc01Plan.FrontDoorWidth;
            var cut = Loc01Util.Group(FrontCutName, root);
            const float doorMin = dx - dw / 2f, doorMax = dx + dw / 2f;
            const float west = Loc01Plan.WestX - 0.15f, east = Loc01Plan.EastX + 0.15f;
            Loc01Util.CutWall(cut, "FrenteBaixaOeste", (west + doorMin) / 2f, fz, doorMin - west, 0.3f, 0f, m);
            Loc01Util.CutWall(cut, "FrenteBaixaLeste", (doorMax + east) / 2f, fz, east - doorMax, 0.3f, 0f, m);
            Loc01Util.Box("PortaBaixa", cut, new Vector3(dx, Loc01Util.CutHeight / 2f, fz), new Vector3(dw, Loc01Util.CutHeight, 0.3f), m.Wood, false, false);
            Loc01Util.Box("PortaBaixaTopo", cut, new Vector3(dx, Loc01Util.CutHeight + 0.015f, fz), new Vector3(dw + 0.01f, 0.03f, 0.31f), m.WallCap, false, false);
            Loc01Util.Box("RodapeFrenteOeste", cut, new Vector3((west + doorMin) / 2f + 0.15f, 0.1f, fz + 0.2f), new Vector3(doorMin - west - 0.3f, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeFrenteLeste", cut, new Vector3((doorMax + east) / 2f, 0.1f, fz + 0.2f), new Vector3(east - doorMax - 0.3f, 0.2f, 0.1f), m.Skirting, false, false);
            foreach (float wx in new[] { Loc01Plan.KitchenWindowX, Loc01Plan.LivingWindowX })
                Loc01Util.Box("PeitorilBaixo", cut, new Vector3(wx, Loc01Util.CutHeight + 0.045f, fz + 0.05f), new Vector3(Loc01Plan.FrontWindowWidth + 0.24f, 0.04f, 0.42f), m.White, false, false);
            return cut;
        }

        /// <summary>Prisma triangular com a cumeeira ao longo de X: base de largura 'width' em Z, altura 'height', comprimento 'length' em X.</summary>
        static Mesh BuildGableMesh(float width, float height, float length)
        {
            float hw = width / 2f, hh = height / 2f, hl = length / 2f;
            // Perfil (z,y): base-sul, base-norte, topo
            Vector2[] p = { new Vector2(-hw, -hh), new Vector2(hw, -hh), new Vector2(0f, hh) };
            var verts = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();
            // Cada face é orientada automaticamente para fora (o prisma é convexo e centrado na origem)
            void Tri(Vector3 a, Vector3 b, Vector3 c)
            {
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f) < 0f) { var t = b; b = c; c = t; }
                int i = verts.Count;
                verts.AddRange(new[] { a, b, c });
                tris.AddRange(new[] { i, i + 1, i + 2 });
            }
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                Tri(a, b, c);
                Tri(a, c, d);
            }
            Vector3 V(float x, Vector2 q) => new Vector3(x, q.y, q.x);
            // Tampas (oeste e leste), base e as duas águas
            Tri(V(-hl, p[0]), V(-hl, p[2]), V(-hl, p[1]));
            Tri(V(hl, p[0]), V(hl, p[1]), V(hl, p[2]));
            Quad(V(-hl, p[0]), V(-hl, p[1]), V(hl, p[1]), V(hl, p[0]));
            Quad(V(-hl, p[0]), V(hl, p[0]), V(hl, p[2]), V(-hl, p[2]));
            Quad(V(-hl, p[1]), V(-hl, p[2]), V(hl, p[2]), V(hl, p[1]));
            var mesh = new Mesh { name = "Frontao" };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            Loc01Prims.ProjectUV(mesh, Vector3.one); // UV em metros para a textura do reboco
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
