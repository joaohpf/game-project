using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// 2º andar caminhável: laje com o vão da escada, paredes externas ocas (a da frente e a leste têm versão inteira e cortada a 1 m),
    /// divisórias baixas (visual a 1 m, colisão inteira) e piso. Os cômodos ficam em builders próprios.
    /// Corredor z -0,05..1,4; quarto do casal no noroeste; quartinho do bebê no nordeste; banheiro ao sul, logo a leste do vão da escada
    /// (que fica colada na parede oeste); escritório fechado a leste do banheiro, com porta para o corredor; sala íntima a leste dele.
    /// </summary>
    public static class Loc01UpperBuilder
    {
        public const string UpperFloorName = "AndarSuperior";
        public const string UpperFrontName = "AndarSuperiorFrente";
        public const string UpperFrontCutName = "AndarSuperiorFrenteBaixa";
        public const string SlabName = "Laje";
        public const float Y0 = Loc01Util.UpperFloorY;
        public const float WallH = 6f - Y0;
        public const float PartitionThickness = 0.12f;
        // Limites internos do 2º andar (faces internas das paredes externas)
        public const float InX0 = -11.7f, InX1 = 1.7f, InZ0 = -4.6f, InZ1 = 4.6f;
        // Banheiro (x -10,58..-7,48) e escritório (x -7,48..-4,0): a parede oeste do banheiro é a face leste do vão da escada
        public const float BathroomX0 = -10.58f, BathroomX1 = -7.48f, StudyX1 = -4.0f;
        public const float BathroomShiftX = BathroomX0 - InX0; // quanto o banheiro (montado em x -11,7..-8,6) anda para leste

        public class Result
        {
            public GameObject Base, Front, FrontCut;
        }

        public static Result Build(Transform root, Loc01Materials m)
        {
            var upper = Loc01Util.Group(UpperFloorName, root);
            BuildSlab(upper, m);
            BuildShell(upper, m);
            BuildPartitions(upper, m);
            Loc01BedroomBuilder.Build(upper, m);
            Loc01NurseryBuilder.Build(upper, m);
            Loc01UpperRoomsBuilder.Build(upper, m);
            var front = Loc01Util.Group(UpperFrontName, root);
            var cut = Loc01Util.Group(UpperFrontCutName, root);
            BuildFrontWalls(front, cut, m);
            return new Result { Base = upper.gameObject, Front = front.gameObject, FrontCut = cut.gameObject };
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
            Piece("LajeOeste", -12.3f, x0, -5.2f, 5.2f);
            Piece("LajeLeste", x1, 2.3f, -5.2f, 5.2f);
            Piece("LajeSul", x0, x1, -5.2f, z0);
            Piece("LajeNorte", x0, x1, z1, 5.2f);

            var floor = Loc01Util.Group("PisoSuperior", upper);
            void Floor(string n, float xa, float xb, float za, float zb, Material mat, float y)
            {
                if (xb - xa < 0.01f || zb - za < 0.01f) return; // o vão da escada encosta na parede oeste: sem faixa de piso a oeste dele
                Loc01Util.Box(n, floor, new Vector3((xa + xb) / 2f, y, (za + zb) / 2f), new Vector3(xb - xa, 0.01f, zb - za), mat, false, false);
            }
            Floor("PisoOeste", InX0, x0, InZ0, InZ1, m.Living, Y0 + 0.005f);
            Floor("PisoLeste", x1, InX1, InZ0, InZ1, m.Living, Y0 + 0.005f);
            Floor("PisoSul", x0, x1, InZ0, z0, m.Living, Y0 + 0.005f);
            Floor("PisoNorte", x0, x1, z1, InZ1, m.Living, Y0 + 0.005f);
            Floor("PisoBanheiro", BathroomX0, BathroomX1, InZ0, -0.05f, m.Kitchen, Y0 + 0.011f);
        }

        /// <summary>Paredes norte e oeste (fixas) com janela do oeste, rodapé; sul e leste vão em BuildFrontWalls.</summary>
        static void BuildShell(Transform upper, Loc01Materials m)
        {
            float cy = Y0 + WallH / 2f;
            Loc01Util.Box("ParedeNorteSup", upper, new Vector3(-5f, cy, 4.75f), new Vector3(14f, WallH, 0.3f), m.Wall, true);
            Loc01Util.Box("ParedeOesteSup", upper, new Vector3(-11.85f, cy, 0f), new Vector3(0.3f, WallH, 9.2f), m.Wall, true);
            Loc01Util.Box("RodapeNorteSup", upper, new Vector3(-5f, Y0 + 0.1f, 4.55f), new Vector3(13.4f, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeOesteSup", upper, new Vector3(-11.65f, Y0 + 0.1f, 0f), new Vector3(0.1f, 0.2f, 9.2f), m.Skirting, false, false);
            var winW = new Vector3(0.36f, 1.1f, 1.3f);
            foreach (float z in new[] { 2.2f, -2.2f })
            {
                var c = new Vector3(-11.85f, Y0 + 1.55f, z);
                Loc01Util.Box("JanelaOesteSup", upper, c, winW, m.Glass, false, false);
                Loc01DecorBuilder.Dress(upper, c, false, 1.3f, 1.1f, m, m.Curtain);
            }
        }

        /// <summary>Paredes sul e leste do 2º andar: inteiras (por fora) e cortadas a 1 m (por dentro), com janelas e peitoris.</summary>
        static void BuildFrontWalls(Transform front, Transform cut, Loc01Materials m)
        {
            float cy = Y0 + WallH / 2f;
            Loc01Util.Box("ParedeSulSup", front, new Vector3(-5f, cy, -4.75f), new Vector3(14f, WallH, 0.3f), m.Wall, true);
            Loc01Util.Box("ParedeLesteSup", front, new Vector3(1.85f, cy, 0f), new Vector3(0.3f, WallH, 9.2f), m.Wall, true);
            Loc01Util.Box("RodapeSulSup", front, new Vector3(-5f, Y0 + 0.1f, -4.55f), new Vector3(13.4f, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteSup", front, new Vector3(1.65f, Y0 + 0.1f, 0f), new Vector3(0.1f, 0.2f, 9.2f), m.Skirting, false, false);
            float wy = Y0 + 1.55f;
            foreach (float x in new[] { -9.5f, -6.5f, -3.5f, -0.5f })
            {
                var c = new Vector3(x, wy, -4.75f);
                Loc01Util.Box("JanelaFrenteSup", front, c, new Vector3(1.3f, 1.1f, 0.36f), m.Glass, false, false);
                Loc01DecorBuilder.Dress(front, c, true, 1.3f, 1.1f, m, m.Curtain);
                Loc01Util.Box("PeitorilFrenteBaixo", cut, new Vector3(x, Y0 + Loc01Util.CutHeight + 0.045f, -4.75f), new Vector3(1.4f, 0.04f, 0.42f), m.White, false, false);
            }
            foreach (float z in new[] { 2.2f, -2.2f })
            {
                var c = new Vector3(1.85f, wy, z);
                Loc01Util.Box("JanelaLesteSup", front, c, new Vector3(0.36f, 1.1f, 1.3f), m.Glass, false, false);
                Loc01DecorBuilder.Dress(front, c, false, 1.3f, 1.1f, m, m.Curtain, -1f);
                Loc01Util.Box("PeitorilLesteBaixo", cut, new Vector3(1.85f, Y0 + Loc01Util.CutHeight + 0.045f, z), new Vector3(0.42f, 0.04f, 1.4f), m.White, false, false);
            }
            Loc01Util.CutWall(cut, "SulBaixa", -5f, -4.75f, 14f, 0.3f, Y0, m);
            Loc01Util.CutWall(cut, "LesteBaixa", 1.85f, 0f, 0.3f, 9.2f, Y0, m);
            Loc01Util.Box("RodapeSulBaixo", cut, new Vector3(-5f, Y0 + 0.1f, -4.55f), new Vector3(13.4f, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteBaixo", cut, new Vector3(1.65f, Y0 + 0.1f, 0f), new Vector3(0.1f, 0.2f, 9.2f), m.Skirting, false, false);
        }

        static void BuildPartitions(Transform upper, Loc01Materials m)
        {
            var p = Loc01Util.Group("Divisorias", upper);
            // Corredor/quartos (z = 1,4): vãos de porta em x -10,2..-9,3 (casal) e -3,2..-2,3 (bebê)
            Partition(p, m, "DivCasal1", -11.7f, -10.2f, 1.4f, 1.4f);
            Partition(p, m, "DivCasal2", -9.3f, -3.2f, 1.4f, 1.4f);
            Partition(p, m, "DivBebe", -2.3f, 1.7f, 1.4f, 1.4f);
            Partition(p, m, "DivQuartos", -4.6f, -4.6f, 1.4f, 4.6f);
            // Banheiro (x -10,58..-7,48; z -4,6..-0,05): parede oeste junto do vão da escada e porta na parede norte
            float half = Loc01DoorBuilder.GapWidth / 2f, bathDoor = Loc01DoorBuilder.BathroomDoorX, studyDoor = Loc01DoorBuilder.StudyDoorX;
            float westWall = BathroomX0 - PartitionThickness / 2f;
            Partition(p, m, "DivBanheiroO", westWall, westWall, InZ0, -0.05f);
            Partition(p, m, "DivBanheiroN1", westWall, bathDoor - half, -0.05f, -0.05f);
            Partition(p, m, "DivBanheiroN2", bathDoor + half, BathroomX1, -0.05f, -0.05f);
            Partition(p, m, "DivBanheiroL", BathroomX1, BathroomX1, InZ0, -0.05f);
            // Escritório (x -7,48..-4,0; z -4,6..-0,05): fechado, com porta na parede norte (para o corredor)
            Partition(p, m, "DivEscritorioN1", BathroomX1, studyDoor - half, -0.05f, -0.05f);
            Partition(p, m, "DivEscritorioN2", studyDoor + half, StudyX1, -0.05f, -0.05f);
            Partition(p, m, "DivEscritorioL", StudyX1, StudyX1, InZ0, -0.05f);
            // Batentes dos vãos
            Jambs(p, m, "BatenteCasal", -10.2f, -9.3f, 1.4f);
            Jambs(p, m, "BatenteBebe", -3.2f, -2.3f, 1.4f);
            Jambs(p, m, "BatenteBanheiro", bathDoor - half, bathDoor + half, -0.05f);
            Jambs(p, m, "BatenteEscritorio", studyDoor - half, studyDoor + half, -0.05f);
            Loc01DoorBuilder.Build(p, m); // folhas das portas (fechadas) nesses quatro vãos
        }

        /// <summary>Divisória entre (xa,za) e (xb,zb): visual a 1 m com tampa escura, colisão na altura inteira do andar.</summary>
        static void Partition(Transform parent, Loc01Materials m, string name, float xa, float xb, float za, float zb)
        {
            float t = PartitionThickness;
            float sx = Mathf.Max(xb - xa, 0f) + (Mathf.Approximately(xa, xb) ? t : 0f);
            float sz = Mathf.Max(zb - za, 0f) + (Mathf.Approximately(za, zb) ? t : 0f);
            float cx = (xa + xb) / 2f, cz = (za + zb) / 2f;
            var g = Loc01Util.Group(name, parent);
            Loc01Util.CutWall(g, "Corte", cx, cz, sx, sz, Y0, m);
            Loc01Util.Box("Rodape", g, new Vector3(cx, Y0 + 0.1f, cz), new Vector3(sx + 0.02f, 0.2f, sz + 0.02f), m.Skirting, false, false);
            var col = Loc01Util.Group("Colisor", g);
            col.localPosition = new Vector3(cx, Y0 + WallH / 2f, cz);
            Loc01Prims.Solid(col, 0f, 0f, 0f, sx, WallH, sz);
        }

        /// <summary>Batentes brancos nos dois lados de um vão de porta aberto (divisória ao longo de X em z).</summary>
        static void Jambs(Transform parent, Loc01Materials m, string name, float xa, float xb, float z)
        {
            foreach (float x in new[] { xa - 0.03f, xb + 0.03f })
                Loc01Util.Box(name, parent, new Vector3(x, Y0 + Loc01Util.CutHeight / 2f, z), new Vector3(0.06f, Loc01Util.CutHeight, 0.2f), m.White, false, false);
        }
    }
}
