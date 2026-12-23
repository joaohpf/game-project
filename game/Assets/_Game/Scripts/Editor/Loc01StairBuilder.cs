using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Escada de madeira da cozinha, encostada na parede oeste (canto sudoeste, onde ficavam a mesa e as cadeiras): sobe para o norte, 1 m de largura, 16 degraus de 0,19 x 0,25 m,
    /// laterais fechadas, corrimão dos dois lados e guarda-corpo no vão do 2º andar.
    /// O corrimão e os balaústres vão até o último degrau (altura da laje), no grupo da escada. Só o guarda-corpo do vão
    /// (horizontal, em cima do piso do 2º andar) vai para o grupo GuardaCorpoVao, que é do 2º andar e some quando o Daniel está no térreo.
    /// O CharacterController sobe por uma rampa invisível (37,5 graus, abaixo do slopeLimit de 45).
    /// Os degraus não têm colisão: só a rampa e as laterais.
    /// </summary>
    public static class Loc01StairBuilder
    {
        public const string StairName = "Escada";
        public const string RampName = "RampaEscada";
        public const string UpperGuardName = "GuardaCorpoVao";
        public const int Risers = 16;
        public const float Tread = 0.25f;
        public const float StartZ = Loc01Plan.StairStartZ; // face do 1º degrau (0,9 m até a parede da frente, para entrar pelo sul)
        public const float Width = Loc01Plan.StairWidth;
        public const float CenterX = Loc01Plan.StairCenterX; // colada na parede oeste do 2º andar
        public static float Riser => Loc01Util.UpperFloorY / Risers;
        public static float EndZ => StartZ + Tread * (Risers - 1); // início do piso do 2º andar
        public static float RampDegrees => Mathf.Atan(Riser / Tread) * Mathf.Rad2Deg;

        /// <summary>Vão da laje: pegada da escada (x, z, largura, comprimento).</summary>
        public static Rect Opening => new Rect(CenterX - Width / 2f, StartZ, Width, EndZ - StartZ);

        public class Result
        {
            public Transform Stair, UpperGuard;
        }

        public static Result Build(Transform root, Loc01Materials m)
        {
            var g = Loc01Util.Group(StairName, root);
            var guard = Loc01Util.Group(UpperGuardName, root);
            float r = Riser;
            float xw = CenterX - Width / 2f, xe = CenterX + Width / 2f;
            for (int i = 1; i <= Risers; i++)
            {
                float front = StartZ + Tread * (i - 1);
                // Espelho: do topo do degrau anterior até o topo deste
                Loc01Util.Box("Espelho" + i, g, new Vector3(CenterX, r * (i - 0.5f), front - 0.01f), new Vector3(Width, r, 0.02f), m.StairPlaster, false, false);
                if (i == Risers) break; // o 16º degrau é o piso do 2º andar
                Loc01Util.Box("Piso" + i, g, new Vector3(CenterX, r * i - 0.02f, front + Tread / 2f - 0.015f), new Vector3(Width, 0.045f, Tread + 0.05f), m.Wood, false, false);
                // Laterais fechadas (perfil de degraus)
                foreach (float sx in new[] { xw + 0.03f, xe - 0.03f })
                    Loc01Util.Box("Lateral" + i, g, new Vector3(sx, r * i / 2f, front + Tread / 2f), new Vector3(0.06f, r * i, Tread), m.StairPlaster, false, false);
            }
            // Longarina de madeira acompanhando os degraus, pelos dois lados, com rodapé no chão
            foreach (float sx in new[] { xw + 0.01f, xe - 0.01f })
            {
                Slanted(g, "Longarina", m.Wood, sx, StartZ, r * 0.55f, EndZ, Loc01Util.UpperFloorY - r * 0.45f, 0.06f);
                g.GetChild(g.childCount - 1).localScale = new Vector3(0.045f, 0.2f, new Vector2(EndZ - StartZ, Loc01Util.UpperFloorY - r).magnitude);
                Loc01Util.Box("RodapeEscada", g, new Vector3(sx, 0.06f, (StartZ + EndZ) / 2f), new Vector3(0.05f, 0.12f, EndZ - StartZ), m.Wood, false, false);
            }
            BuildRails(g, guard, m);
            // chanfro só nas peças de madeira: no reboco ele desenharia frisos entre os degraus
            foreach (Transform piece in g)
                if (piece.name.StartsWith("Piso") || piece.name == "Longarina") Loc01Bevel.Apply(piece.gameObject, 0.012f);
            BuildColliders(g);
            return new Result { Stair = g, UpperGuard = guard };
        }

        static void BuildRails(Transform g, Transform guard, Loc01Materials m)
        {
            float r = Riser;
            float slab = Loc01Util.UpperFloorY;
            float slope = r / Tread;
            float y0 = r + 0.9f, z0 = StartZ + 0.125f;
            float yEnd = y0 + slope * (EndZ - z0); // altura do corrimão no último degrau (o piso do 2º andar), 0,9 m sobre a linha dos degraus
            foreach (float sx in new[] { CenterX - Width / 2f + 0.03f, CenterX + Width / 2f - 0.03f })
            {
                // Corrimão inclinado e balaústres vão até o último degrau, juntos no grupo da escada (sempre visíveis):
                // no térreo o trecho acima da laje aparece subindo pelo vão, e no 2º andar encontra o guarda-corpo do vão.
                Slanted(g, "Corrimao", m.Wood, sx, z0, y0, EndZ, yEnd, 0.06f);
                for (int i = 1; i <= Risers - 1; i += 2)
                {
                    float z = StartZ + Tread * (i - 1) + 0.125f;
                    Loc01Util.Box("Balaustre", g, new Vector3(sx, r * i + 0.45f, z), new Vector3(0.035f, 0.9f, 0.035f), m.WoodDark, false, false);
                }
                // Poste de arranque e poste do topo (do piso do 2º andar até o corrimão)
                Loc01Util.Box("PosteBase", g, new Vector3(sx, 0.55f, StartZ + 0.04f), new Vector3(0.08f, 1.1f, 0.08f), m.WoodDark, false, false);
                Loc01Util.Box("PosteTopo", g, new Vector3(sx, slab + (yEnd - slab) / 2f, EndZ - 0.04f), new Vector3(0.07f, yEnd - slab, 0.07f), m.WoodDark, false, false);
                // Guarda-corpo no vão, no nível do 2º andar (some junto com o 2º andar)
                float gy = slab;
                float gx = sx + Mathf.Sign(sx - CenterX) * 0.04f;
                Loc01Util.Box("GuardaCorpo", guard, new Vector3(gx, gy + 0.95f, (StartZ + EndZ) / 2f), new Vector3(0.05f, 0.05f, EndZ - StartZ), m.Wood, false, false);
                for (int k = 0; k < 4; k++)
                    Loc01Util.Box("PosteGuarda", guard, new Vector3(gx, gy + 0.475f, Mathf.Lerp(StartZ, EndZ, k / 3f)), new Vector3(0.06f, 0.95f, 0.06f), m.WoodDark, false, false);
            }
            Loc01Util.Box("GuardaCorpoSul", guard, new Vector3(CenterX, slab + 0.95f, StartZ - 0.03f), new Vector3(Width + 0.1f, 0.05f, 0.05f), m.Wood, false, false);
            Loc01Util.Box("GuardaCorpoSulBaixo", guard, new Vector3(CenterX, slab + 0.5f, StartZ - 0.03f), new Vector3(Width + 0.1f, 0.04f, 0.04f), m.Wood, false, false);
        }

        /// <summary>Barra reta entre dois pontos (z, y) na mesma largura x.</summary>
        static void Slanted(Transform parent, string name, Material mat, float x, float z0, float y0, float z1, float y1, float thick)
        {
            var a = new Vector3(x, y0, z0);
            var b = new Vector3(x, y1, z1);
            var go = Loc01Util.Box(name, parent, (a + b) / 2f, new Vector3(thick, thick, (b - a).magnitude), mat, false, false);
            go.transform.localRotation = Quaternion.LookRotation(b - a);
        }

        static void BuildColliders(Transform g)
        {
            // Rampa invisível pela linha da quina dos degraus (2 cm abaixo, para o pé não flutuar)
            float r = Riser;
            var p0 = new Vector3(CenterX, r - 0.02f, StartZ);
            var p1 = new Vector3(CenterX, Loc01Util.UpperFloorY - 0.02f, EndZ);
            float len = (p1 - p0).magnitude;
            var ramp = Loc01Util.Group(RampName, g);
            var rot = Quaternion.Euler(-RampDegrees, 0f, 0f);
            ramp.localRotation = rot;
            ramp.localPosition = (p0 + p1) / 2f - rot * Vector3.up * 0.1f;
            Loc01Prims.Solid(ramp, 0f, 0f, 0f, Width, 0.2f, len);

            // Laterais da escada (do chão até 1 m acima do 2º andar) e guarda-corpo do lado sul do vão
            float top = Loc01Util.UpperFloorY + 1f;
            foreach (float side in new[] { -1f, 1f })
            {
                var c = Loc01Util.Group("ColisorLateral", g);
                c.localPosition = new Vector3(CenterX + side * (Width / 2f + 0.05f), top / 2f, (StartZ + EndZ) / 2f);
                Loc01Prims.Solid(c, 0f, 0f, 0f, 0.1f, top, EndZ - StartZ);
            }
            var south = Loc01Util.Group("ColisorGuardaSul", g);
            south.localPosition = new Vector3(CenterX, Loc01Util.UpperFloorY + 0.5f, StartZ - 0.05f);
            Loc01Prims.Solid(south, 0f, 0f, 0f, Width + 0.2f, 1f, 0.1f);
        }
    }
}
