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
        /// <summary>Janela do oeste (a única do térreo, no trecho livre ao norte da escada), vidro e vestimenta.</summary>
        public static void BuildWestWindows(Transform root, Loc01Materials m)
        {
            var parent = Loc01Util.Group("JanelasOeste", root);
            const float w = Loc01Plan.WestWindowWidth;
            var a = Loc01Util.Box("JanelaOeste", parent, new Vector3(Loc01Plan.WestX, 1.65f, Loc01Plan.WestWindowZ), new Vector3(0.36f, 1.1f, w), m.Glass, false, false);
            Dress(parent, a.transform.position, false, w, 1.1f, m, m.Curtain);
        }

        /// <summary>Caixilho + peitoril + varão + duas cortinas, do lado de dentro. 'alongX' = janela na parede da frente (norte/sul).</summary>
        public static void Dress(Transform parent, Vector3 c, bool alongX, float w, float h, Loc01Materials m, Material curtain, float inwardSign = 1f)
        {
            // Para a parede da frente (z = Loc01Plan.FrontZ) o lado de dentro é +z; para a do oeste (x = Loc01Plan.WestX) é +x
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
            foreach (Transform piece in parent)
                if (piece.name.StartsWith("Caixilho") || piece.name == "Peitoril") Loc01Bevel.Apply(piece.gameObject, 0.012f);
            float panelW = 0.55f, panelH = h + 0.5f;
            foreach (float side in new[] { -1f, 1f })
            {
                // Cortina aberta: cada lado cobre um pouco da borda da janela
                float seed = side < 0f ? 0.4f : 2.3f;
                var panel = Loc01Loft.Place("Cortina", parent, At(side * (w / 2f - 0.02f), -0.03f + panelH / 2f, 0.28f), curtain,
                    "Cortina_" + Mathf.RoundToInt(panelH * 1000f) + (side < 0f ? "_E" : "_D"),
                    () => Loc01Cloth.Hanging(panelW, panelH, 0f, 0f, 4f, 0.012f, 0.023f, 0.03f, 0.008f, seed));
                panel.transform.localRotation = Quaternion.LookRotation(inward);
            }
        }

        /// <summary>Quadros, relógio, espelho e planta, nas paredes que a câmera enxerga (norte e oeste).</summary>
        public static void BuildWallDecor(Transform moveis)
        {
            const float north = Loc01Plan.InNorth - 0.02f, west = Loc01Plan.InWest + 0.02f, tv = Loc01Plan.TvX;
            // Sala: dois quadros acima da TV e o espelho entre a cozinha e o móvel
            Loc01Props.Place("hanging_picture_frame_01", moveis, "QuadroParede", new Vector3(tv - 0.35f, 1.6f, north), 180f, 0.55f);
            Loc01Props.Place("hanging_picture_frame_02", moveis, "QuadroParede2", new Vector3(tv + 0.4f, 1.7f, north), 180f, 0.45f);
            Loc01Props.Place("ornate_mirror_01", moveis, "EspelhoSala", new Vector3(Loc01Plan.KitchenLivingX + 0.2f, 1.15f, north), 180f, 0.75f);
            // Cozinha: relógio sobre o canto da lixeira e quadro ao pé da escada
            Loc01Props.Place("wall_clock", moveis, "Relogio", new Vector3(-7.3f, 2.15f, north), 180f, 0.3f);
            Loc01Props.Place("hanging_picture_frame_02", moveis, "QuadroCozinha", new Vector3(west, 1.6f, Loc01Plan.InSouth + 0.45f), 90f, 0.5f);
            Loc01Props.Place("potted_plant_04", moveis, "PlantaCozinha", new Vector3(Loc01Plan.InWest + 0.3f, 0f, 1.65f), 0f, 0.8f, true);
        }
    }
}
