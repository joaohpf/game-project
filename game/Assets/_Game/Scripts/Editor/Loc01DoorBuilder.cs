using Game.Props;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Portas dos cômodos do 2º andar que dão para o corredor (casal, bebê, banheiro e escritório): batente, folha de madeira com
    /// maçaneta nos dois lados, pivô na dobradiça (HingedDoor) e DoorInteraction. Começam FECHADAS (colisor da folha ligado) e abrem
    /// para dentro do cômodo. A do quarto do bebê não abre: sem interação.
    /// </summary>
    public static class Loc01DoorBuilder
    {
        public const string GroupName = "Portas";
        public const string BedroomDoorName = "PortaCasal";
        public const string NurseryDoorName = "PortaBebe";
        public const string BathroomDoorName = "PortaBanheiro";
        public const string StudyDoorName = "PortaEscritorio";
        public const string PivotName = "Pivote";
        public const string LeafName = "Folha";
        public const float DoorHeight = 2.0f;
        public const float GapWidth = 0.9f;
        const float Y0 = Loc01Util.UpperFloorY;

        public static void Build(Transform parent, Loc01Materials m)
        {
            var g = Loc01Util.Group(GroupName, parent);
            // Dobradiça no lado oeste do vão: -90 abre para o norte, 90 para o sul
            const float north = Loc01Plan.CorridorNorthZ, south = Loc01Plan.CorridorSouthZ;
            Door(g, m, BedroomDoorName, Loc01Plan.BedroomDoorX, north, -90f);
            Door(g, m, NurseryDoorName, Loc01Plan.NurseryDoorX, north, null);
            Door(g, m, BathroomDoorName, Loc01Plan.BathroomDoorX, south, 90f);
            Door(g, m, StudyDoorName, Loc01Plan.StudyDoorX, south, 90f);
        }

        /// <summary>openAngle nulo = porta que não abre.</summary>
        static void Door(Transform parent, Loc01Materials m, string name, float cx, float cz, float? openAngle)
        {
            var root = Loc01Util.Group(name, parent);
            root.localPosition = new Vector3(cx, Y0, cz);
            // Batente: dois montantes e a verga
            foreach (float x in new[] { -GapWidth / 2f - 0.03f, GapWidth / 2f + 0.03f })
                Loc01Util.Box("BatenteMontante", root, new Vector3(x, DoorHeight / 2f, 0f), new Vector3(0.06f, DoorHeight, 0.18f), m.White, false, false);
            Loc01Util.Box("BatenteVerga", root, new Vector3(0f, DoorHeight + 0.03f, 0f), new Vector3(GapWidth + 0.12f, 0.06f, 0.18f), m.White, false, false);

            // Pivô na dobradiça (oeste do vão); a folha parte dele para o leste
            var pivot = Loc01Util.Group(PivotName, root);
            pivot.localPosition = new Vector3(-GapWidth / 2f, 0f, 0f);
            float w = GapWidth - 0.04f;
            var leaf = Loc01Util.Box(LeafName, pivot, new Vector3(w / 2f + 0.01f, DoorHeight / 2f, 0f), new Vector3(w, DoorHeight - 0.04f, 0.04f), m.WoodLight, true);
            foreach (float side in new[] { -1f, 1f })
            {
                // Almofadas com moldura, no jeito das portas da cozinha
                foreach (var (y, h) in new[] { (0.55f, 0.75f), (1.45f, 0.8f) })
                {
                    foreach (float dy in new[] { -h / 2f, h / 2f })
                        Loc01Util.Box("Moldura", pivot, new Vector3(w / 2f, y + dy, side * 0.026f), new Vector3(w - 0.22f, 0.04f, 0.012f), m.WoodDark, false, false);
                    foreach (float dx in new[] { 0.13f, w - 0.13f })
                        Loc01Util.Box("Moldura", pivot, new Vector3(dx, y, side * 0.026f), new Vector3(0.04f, h, 0.012f), m.WoodDark, false, false);
                }
                Loc01Util.Box("Macaneta", pivot, new Vector3(w - 0.08f, 1.0f, side * 0.04f), new Vector3(0.12f, 0.025f, 0.04f), m.Gold, false, false);
                Loc01Util.Box("Espelho", pivot, new Vector3(w - 0.02f, 1.0f, side * 0.022f), new Vector3(0.05f, 0.18f, 0.008f), m.Gold, false, false);
            }

            Loc01Bevel.ApplyAll(pivot, Loc01Finish.BevelRadius);
            if (openAngle == null) return;

            var hinged = root.gameObject.AddComponent<HingedDoor>();
            var so = new SerializedObject(hinged);
            so.FindProperty("pivot").objectReferenceValue = pivot;
            so.FindProperty("openAngle").floatValue = openAngle.Value;
            so.FindProperty("duration").floatValue = 0.45f;
            so.ApplyModifiedPropertiesWithoutUndo();

            var inter = root.gameObject.AddComponent<DoorInteraction>();
            var so2 = new SerializedObject(inter);
            so2.FindProperty("blocker").objectReferenceValue = leaf.GetComponent<Collider>();
            so2.FindProperty("interactPoint").objectReferenceValue = root;
            so2.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
