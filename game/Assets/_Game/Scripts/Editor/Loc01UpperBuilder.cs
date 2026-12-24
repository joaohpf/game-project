using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// 2º andar caminhável: laje com o vão da escada, paredes externas ocas (a da frente e a leste têm versão inteira e cortada a 1 m),
    /// divisórias baixas (visual a 1 m, colisão inteira) e piso. Os cômodos ficam em builders próprios; medidas em Loc01Plan.
    /// Corredor no meio; ao norte o quarto do casal e o quarto do bebê (fechado), ao sul o banheiro e o escritório; a escada chega no hall a noroeste.
    /// </summary>
    public static class Loc01UpperBuilder
    {
        public const string UpperFloorName = "AndarSuperior";
        public const string UpperFrontName = "AndarSuperiorFrente";
        public const string UpperFrontCutName = "AndarSuperiorFrenteBaixa";
        public const string SlabName = "Laje";
        public const string PartitionsName = "Divisorias";
        public const string NurseryBlockName = "QuartoBebeFechado";
        public const string NurseryCapName = "TampaQuartoBebe";
        public const string NurseryBackName = "FundoQuartoBebe";
        public const string NurseryEastName = "QuartoFechadoLeste";
        public const float Y0 = Loc01Util.UpperFloorY;
        public const float WallH = 6f - Y0;

        public class Result
        {
            public GameObject Base, Front, FrontCut;
            public Transform Doors; // portas com os batentes: o OcclusionFader apaga a que tapar o Daniel
            public Transform[] Rooms; // grupos com os móveis de cada cômodo
        }

        public static Result Build(Transform root, Loc01Materials m)
        {
            var upper = Loc01Util.Group(UpperFloorName, root);
            BuildSlab(upper, m);
            BuildShell(upper, m);
            BuildPartitions(upper, m);
            var rooms = new System.Collections.Generic.List<Transform>
            {
                Loc01BedroomBuilder.Build(upper, m),
                Loc01UpperStudyBuilder.Build(upper, m),
            };
            rooms.AddRange(Loc01UpperRoomsBuilder.Build(upper, m));
            SealNursery(upper, m);
            var front = Loc01Util.Group(UpperFrontName, root);
            var cut = Loc01Util.Group(UpperFrontCutName, root);
            BuildFrontWalls(front, cut, m);
            return new Result { Base = upper.gameObject, Doors = upper.Find(PartitionsName + "/" + Loc01DoorBuilder.GroupName), Front = front.gameObject, FrontCut = cut.gameObject, Rooms = rooms.ToArray() };
        }

        /// <summary>
        /// Quarto do bebê ainda não revelado (cenas 1 a 5): a porta não abre e o interior é um bloco quase preto até a altura do
        /// corte (some atrás da porta mesmo que ela fique transparente), com colisão cheia. Na cena 6 o NurseryStates troca este bloco
        /// pelos móveis do Loc01NurseryBuilder (ver Loc01PaintBuilder).
        /// </summary>
        static void SealNursery(Transform upper, Loc01Materials m)
        {
            var r = Loc01Plan.Nursery;
            var g = Loc01Util.Group(NurseryBlockName, upper);
            var dark = Loc01Materials.Plain("M_Loc01_QuartoFechado", new Color(0.015f, 0.012f, 0.012f), 0f);
            dark.shader = Shader.Find("Universal Render Pipeline/Unlit"); // nenhuma luz refletida: lê como escuro não revelado
            // 5 mm por dentro das faces e entre as alturas do corpo e da tampa das divisórias: nenhuma face coincide
            const float height = Loc01Util.LowCutHeight + 0.02f, gap = 0.005f;
            Loc01Util.Box(NurseryCapName, g, new Vector3(r.center.x, Y0 + height / 2f, r.center.y), new Vector3(r.width - gap * 2f, height, r.height - gap * 2f), dark, false, false);
            // as faces internas acima da tampa somem no mesmo escuro: a parede norte inteira e a leste até a altura do corte (1 m)
            Loc01Util.Box(NurseryEastName, g, new Vector3(r.xMax - gap / 2f, Y0 + (height + Loc01Util.CutHeight) / 2f, r.center.y),
                new Vector3(gap, Loc01Util.CutHeight - height, r.height), dark, false, false);
            Loc01Util.Box(NurseryBackName, g, new Vector3(r.center.x, Y0 + (Loc01Util.LowCutHeight + WallH) / 2f, r.yMax - gap / 2f),
                new Vector3(r.width, WallH - Loc01Util.LowCutHeight, gap), dark, false, false);
            var col = Loc01Util.Group("Colisor", g);
            col.localPosition = new Vector3(r.center.x, Y0 + WallH / 2f, r.center.y);
            Loc01Prims.Solid(col, 0f, 0f, 0f, r.width, WallH, r.height);
        }

        /// <summary>Laje (colisão) em quatro peças ao redor do vão da escada, mais o piso de madeira por cima (só visual).</summary>
        static void BuildSlab(Transform upper, Loc01Materials m)
        {
            var s = Loc01StairBuilder.Opening; // x, z, largura, comprimento (Rect)
            float x0 = s.xMin, x1 = s.xMax, z0 = s.yMin, z1 = s.yMax;
            var slab = Loc01Util.Group(SlabName, upper);
            void Piece(string n, float xa, float xb, float za, float zb)
            {
                Loc01Util.Box(n, slab, new Vector3((xa + xb) / 2f, 3.01f, (za + zb) / 2f), new Vector3(xb - xa, 0.12f, zb - za), m.Wall, true);
            }
            const float w = Loc01Plan.WestX - 0.3f, e = Loc01Plan.EastX + 0.3f, s0 = Loc01Plan.FrontZ - 0.2f, n0 = Loc01Plan.BackZ + 0.2f;
            Piece("LajeOeste", w, x0, s0, n0);
            Piece("LajeLeste", x1, e, s0, n0);
            Piece("LajeSul", x0, x1, s0, z0);
            Piece("LajeNorte", x0, x1, z1, n0);

            var floor = Loc01Util.Group("PisoSuperior", upper);
            void Floor(string n, float xa, float xb, float za, float zb, Material mat, float y)
            {
                if (xb - xa < 0.01f || zb - za < 0.01f) return; // o vão da escada encosta na parede oeste: sem faixa de piso a oeste dele
                Loc01Util.Box(n, floor, new Vector3((xa + xb) / 2f, y, (za + zb) / 2f), new Vector3(xb - xa, 0.01f, zb - za), mat, false, false);
            }
            const float ix0 = Loc01Plan.UpInWest, ix1 = Loc01Plan.UpInEast, iz0 = Loc01Plan.UpInSouth, iz1 = Loc01Plan.UpInNorth;
            Floor("PisoOeste", ix0, x0, iz0, iz1, m.Living, Y0 + 0.005f);
            Floor("PisoLeste", x1, ix1, iz0, iz1, m.Living, Y0 + 0.005f);
            Floor("PisoSul", x0, x1, iz0, z0, m.Living, Y0 + 0.005f);
            Floor("PisoNorte", x0, x1, z1, iz1, m.Living, Y0 + 0.005f);
            var bath = Loc01Plan.Bathroom;
            Floor("PisoBanheiro", bath.xMin, bath.xMax, bath.yMin, bath.yMax, m.Kitchen, Y0 + 0.011f);
        }

        /// <summary>Paredes norte e oeste (fixas) com janela do oeste, rodapé; sul e leste vão em BuildFrontWalls.</summary>
        static void BuildShell(Transform upper, Loc01Materials m)
        {
            float cy = Y0 + WallH / 2f;
            const float cx = Loc01Plan.CenterX, west = Loc01Plan.UpperWestX, north = Loc01Plan.UpperNorthZ;
            const float depth = Loc01Plan.UpInNorth - Loc01Plan.UpInSouth, len = Loc01Plan.Width;
            Loc01Util.Box("ParedeNorteSup", upper, new Vector3(cx, cy, north), new Vector3(len, WallH, 0.3f), m.Wall, true);
            Loc01Util.Box("ParedeOesteSup", upper, new Vector3(west, cy, 0f), new Vector3(0.3f, WallH, depth), m.Wall, true);
            Loc01Util.Box("RodapeNorteSup", upper, new Vector3(cx, Y0 + 0.1f, north - 0.2f), new Vector3(len - 0.6f, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeOesteSup", upper, new Vector3(west + 0.2f, Y0 + 0.1f, 0f), new Vector3(0.1f, 0.2f, depth), m.Skirting, false, false);
            var winW = new Vector3(0.36f, 1.1f, 1.3f);
            foreach (float z in new[] { 2.2f, -1.2f })
            {
                var c = new Vector3(west, Y0 + 1.55f, z);
                Loc01Util.Box("JanelaOesteSup", upper, c, winW, m.Glass, false, false);
                Loc01DecorBuilder.Dress(upper, c, false, 1.3f, 1.1f, m, m.Curtain);
            }
        }

        /// <summary>Paredes sul e leste do 2º andar: inteiras (por fora) e cortadas a 1 m (por dentro), com janelas e peitoris.</summary>
        static void BuildFrontWalls(Transform front, Transform cut, Loc01Materials m)
        {
            float cy = Y0 + WallH / 2f;
            const float cx = Loc01Plan.CenterX, south = Loc01Plan.UpperSouthZ, east = Loc01Plan.UpperEastX;
            const float depth = Loc01Plan.UpInNorth - Loc01Plan.UpInSouth, len = Loc01Plan.Width;
            Loc01Util.Box("ParedeSulSup", front, new Vector3(cx, cy, south), new Vector3(len, WallH, 0.3f), m.Wall, true);
            Loc01Util.Box("ParedeLesteSup", front, new Vector3(east, cy, 0f), new Vector3(0.3f, WallH, depth), m.Wall, true);
            Loc01Util.Box("RodapeSulSup", front, new Vector3(cx, Y0 + 0.1f, south + 0.2f), new Vector3(len - 0.6f, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteSup", front, new Vector3(east - 0.2f, Y0 + 0.1f, 0f), new Vector3(0.1f, 0.2f, depth), m.Skirting, false, false);
            float wy = Y0 + 1.55f;
            foreach (float x in new[] { -5.5f, -2.95f, 0.1f }) // banheiro e duas no escritório
            {
                var c = new Vector3(x, wy, south);
                Loc01Util.Box("JanelaFrenteSup", front, c, new Vector3(1.3f, 1.1f, 0.36f), m.Glass, false, false);
                Loc01DecorBuilder.Dress(front, c, true, 1.3f, 1.1f, m, m.Curtain);
                Loc01Util.Box("PeitorilFrenteBaixo", cut, new Vector3(x, Y0 + Loc01Util.CutHeight + 0.045f, south), new Vector3(1.4f, 0.04f, 0.42f), m.White, false, false);
            }
            foreach (float z in new[] { 1.8f, -1.95f }) // no meio do quarto do bebê e do escritório, longe das divisórias
            {
                var c = new Vector3(east, wy, z);
                Loc01Util.Box("JanelaLesteSup", front, c, new Vector3(0.36f, 1.1f, 1.3f), m.Glass, false, false);
                Loc01DecorBuilder.Dress(front, c, false, 1.3f, 1.1f, m, m.Curtain, -1f);
                // no quarto do bebê, visto por dentro, não há janela: nada de peitoril saindo do escuro
                if (z > Loc01Plan.Nursery.yMin && z < Loc01Plan.Nursery.yMax) continue;
                Loc01Util.Box("PeitorilLesteBaixo", cut, new Vector3(east, Y0 + Loc01Util.CutHeight + 0.045f, z), new Vector3(0.42f, 0.04f, 1.4f), m.White, false, false);
            }
            Loc01Util.CutWall(cut, "SulBaixa", cx, south, len, 0.3f, Y0, m);
            Loc01Util.CutWall(cut, "LesteBaixa", east, 0f, 0.3f, depth, Y0, m);
            Loc01Util.Box("RodapeSulBaixo", cut, new Vector3(cx, Y0 + 0.1f, south + 0.2f), new Vector3(len - 0.6f, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteBaixo", cut, new Vector3(east - 0.2f, Y0 + 0.1f, 0f), new Vector3(0.1f, 0.2f, depth), m.Skirting, false, false);
        }

        static void BuildPartitions(Transform upper, Loc01Materials m)
        {
            var p = Loc01Util.Group(PartitionsName, upper);
            const float south = Loc01Plan.UpInSouth, north = Loc01Plan.UpInNorth, east = Loc01Plan.UpInEast;
            const float down = Loc01Plan.CorridorSouthZ, up = Loc01Plan.CorridorNorthZ, landing = Loc01Plan.LandingWallX;
            const float bath = Loc01Plan.BathStudyX, bed = Loc01Plan.BedroomWestX, nursery = Loc01Plan.NurseryWestX;
            const float half = Loc01Plan.PartitionThickness / 2f;
            float gap = Loc01DoorBuilder.GapWidth / 2f;
            const float bathDoor = Loc01Plan.BathroomDoorX, studyDoor = Loc01Plan.StudyDoorX, bedDoor = Loc01Plan.BedroomDoorX, nurseryDoor = Loc01Plan.NurseryDoorX;

            // Ao sul do corredor
            Partition(p, m, "DivBanheiroO", landing, landing, south, down + half);
            Partition(p, m, "DivEscritorioO", bath, bath, south, down + half);
            Partition(p, m, "DivBanheiroN1", landing, bathDoor - gap, down, down);
            Partition(p, m, "DivEscritorioN1", bathDoor + gap, studyDoor - gap, down, down);
            Partition(p, m, "DivEscritorioN2", studyDoor + gap, east, down, down);
            // Ao norte do corredor: o que fica entre a câmera e o quarto do casal é mais baixo (só o visual)
            const float low = Loc01Util.LowCutHeight;
            Partition(p, m, "DivCasalO", bed, bed, up - half, north);
            Partition(p, m, "DivBebeO", nursery, nursery, up - half, north, low);
            Partition(p, m, "DivCasalS1", bed, bedDoor - gap, up, up, low);
            Partition(p, m, "DivCasalS2", bedDoor + gap, nursery, up, up, low);
            Partition(p, m, "DivBebeS1", nursery, nurseryDoor - gap, up, up, low);
            Partition(p, m, "DivBebeS2", nurseryDoor + gap, east, up, up, low);
            Loc01DoorBuilder.Build(p, m); // portas (fechadas) com os batentes nos vãos
        }

        /// <summary>Divisória entre (xa,za) e (xb,zb): visual cortado com tampa escura, colisão na altura inteira do andar.</summary>
        static void Partition(Transform parent, Loc01Materials m, string name, float xa, float xb, float za, float zb, float height = Loc01Util.CutHeight)
        {
            float t = Loc01Plan.PartitionThickness;
            float sx = Mathf.Max(xb - xa, 0f) + (Mathf.Approximately(xa, xb) ? t : 0f);
            float sz = Mathf.Max(zb - za, 0f) + (Mathf.Approximately(za, zb) ? t : 0f);
            float cx = (xa + xb) / 2f, cz = (za + zb) / 2f;
            var g = Loc01Util.Group(name, parent);
            Loc01Util.CutWall(g, "Corte", cx, cz, sx, sz, Y0, m, height);
            Loc01Util.Box("Rodape", g, new Vector3(cx, Y0 + 0.1f, cz), new Vector3(sx + 0.02f, 0.2f, sz + 0.02f), m.Skirting, false, false);
            var col = Loc01Util.Group("Colisor", g);
            col.localPosition = new Vector3(cx, Y0 + WallH / 2f, cz);
            Loc01Prims.Solid(col, 0f, 0f, 0f, sx, WallH, sz);
        }
    }
}
