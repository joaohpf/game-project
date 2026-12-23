using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Decoração da casa: janelas do lado oeste, caixilhos e cortinas, quadros, relógio e planta da cozinha.
    /// Os caixilhos e cortinas das janelas da frente ficam no grupo da fachada (somem junto com ela quando o Daniel entra).
    /// </summary>
    public static class Loc01DecorBuilder
    {
        /// <summary>Única janela oeste do térreo: no trecho livre da parede, ao norte da escada (que cobre z -3,9..-0,15 e a parede atrás dela).</summary>
        public const float WestWindowZ = 1.4f;

        /// <summary>Janelas do oeste (cozinha.tscn: JanelaOeste e JanelaOesteSul), vidro e vestimenta.</summary>
        public static void BuildWestWindows(Transform root, Transform moveis, Loc01Materials m)
        {
            var parent = Loc01Util.Group("JanelasOeste", root);
            var a = Loc01Util.Box("JanelaOeste", parent, new Vector3(-12f, 1.65f, WestWindowZ), new Vector3(0.36f, 1.1f, 1.6f), m.Glass, false, false);
            Dress(parent, a.transform.position, false, 1.6f, 1.1f, m, m.Curtain);
        }

        /// <summary>Caixilho + peitoril + varão + duas cortinas, do lado de dentro. 'alongX' = janela na parede da frente (norte/sul).</summary>
        public static void Dress(Transform parent, Vector3 c, bool alongX, float w, float h, Loc01Materials m, Material curtain, float inwardSign = 1f)
        {
            // Para a parede da frente (z=-5) o lado de dentro é +z; para a do oeste (x=-12) é +x
            Vector3 inward = (alongX ? Vector3.forward : Vector3.right) * inwardSign;
            Vector3 along = alongX ? Vector3.right : Vector3.forward;
            Vector3 Size(float a, float y, float d) => alongX ? new Vector3(a, y, d) : new Vector3(d, y, a);
            Vector3 At(float a, float y, float d) => c + along * a + Vector3.up * y + inward * d;

            Loc01Util.Box("CaixilhoTopo", parent, At(0f, h / 2f + 0.03f, 0f), Size(w + 0.12f, 0.06f, 0.4f), m.White);
            Loc01Util.Box("CaixilhoBase", parent, At(0f, -h / 2f - 0.025f, 0f), Size(w + 0.12f, 0.05f, 0.4f), m.White);
            Loc01Util.Box("CaixilhoEsquerdo", parent, At(-w / 2f - 0.03f, 0f, 0f), Size(0.06f, h, 0.4f), m.White);
            Loc01Util.Box("CaixilhoDireito", parent, At(w / 2f + 0.03f, 0f, 0f), Size(0.06f, h, 0.4f), m.White);
            Loc01Util.Box("TravessaVertical", parent, At(0f, 0f, 0f), Size(0.04f, h, 0.38f), m.White);
            Loc01Util.Box("TravessaHorizontal", parent, At(0f, 0.1f, 0f), Size(w, 0.04f, 0.38f), m.White);
            Loc01Util.Box("Peitoril", parent, At(0f, -h / 2f - 0.06f, 0.2f), Size(w + 0.24f, 0.04f, 0.2f), m.White);
            Loc01Util.Box("Varao", parent, At(0f, h / 2f + 0.2f, 0.26f), Size(w + 0.6f, 0.025f, 0.025f), m.DarkMetal);
            float panelW = 0.55f, panelH = h + 0.5f;
            foreach (float side in new[] { -1f, 1f })
            {
                // Cortina aberta: cada lado cobre um pouco da borda da janela
                Loc01Util.Box("Cortina", parent, At(side * (w / 2f - 0.02f + 0.0f), -0.03f, 0.28f), Size(panelW, panelH, 0.04f), curtain);
            }
        }

        /// <summary>Quadros, relógio e planta da cozinha, nas paredes que a câmera enxerga (norte e oeste).</summary>
        public static void BuildWallDecor(Transform moveis)
        {
            // Parede norte (z = 4,85): quadros acima da TV, relógio da cozinha
            Loc01Props.Place("hanging_picture_frame_01", moveis, "QuadroParede", new Vector3(-4.0f, 1.55f, 4.83f), 180f, 0.6f);
            Loc01Props.Place("hanging_picture_frame_02", moveis, "QuadroParede2", new Vector3(-3.0f, 1.65f, 4.83f), 180f, 0.5f);
            Loc01Props.Place("wall_clock", moveis, "Relogio", new Vector3(-5.6f, 2.15f, 4.83f), 180f, 0.3f);
            // Parede oeste (x = -11,85): quadro entre as janelas
            Loc01Props.Place("hanging_picture_frame_02", moveis, "QuadroCozinha", new Vector3(-11.83f, 1.6f, 3.1f), 90f, 0.5f); // ao norte da janela, entre a lixeira e a geladeira
            Loc01Props.Place("potted_plant_04", moveis, "PlantaCozinha", new Vector3(-11.45f, 0f, 1.9f), 0f, 0.8f, true);
        }
    }
}
