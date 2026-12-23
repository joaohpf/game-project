using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Detalhes de "casa real" do térreo: batentes de porta (inteiros e cortados), interruptores, tomadas,
    /// capacho, lâmpadas de teto, aparador com espelho no canto da antiga escada e quadros extras.
    /// </summary>
    public static class Loc01DetailBuilder
    {
        public const string CeilingLampKitchenName = "LampadaCozinha";
        public const string CeilingLampLivingName = "LampadaSala";
        public const string SideboardName = "Aparador";
        public static readonly Vector3 KitchenLampPos = new Vector3(-9.6f, 2.5f, 1.0f);
        public static readonly Vector3 LivingLampPos = new Vector3(-1.5f, 2.5f, 0.3f);

        public static void Build(Transform moveis, Loc01Materials m, Transform eastFull, Transform eastCut, Transform frontFull, Transform frontCut)
        {
            // Batentes: porta da frente (1,1 m) e vão leste (3,2 m), nas duas versões da parede
            Frame(frontFull, m, "BatenteFrente", new Vector3(-4f, 0f, -4.88f), false, 1.1f, 2.2f);
            Frame(frontCut, m, "BatenteFrenteBaixo", new Vector3(-4f, 0f, -4.88f), false, 1.1f, Loc01Util.CutHeight);
            Frame(eastFull, m, "BatenteLeste", new Vector3(1.88f, 0f, 0f), true, 3.2f, 2.25f);
            Frame(eastCut, m, "BatenteLesteBaixo", new Vector3(1.88f, 0f, 0f), true, 3.2f, Loc01Util.CutHeight);

            // Capacho e tapete da porta da frente
            Loc01Util.Box("Capacho", moveis, new Vector3(-4f, 0.012f, -4.35f), new Vector3(0.9f, 0.024f, 0.55f), m.RugKitchen, false, false);
            // Interruptores e tomadas (paredes que a câmera vê)
            Switch(moveis, m, new Vector3(1.835f, 1.2f, 1.9f), 270f);
            Switch(moveis, m, new Vector3(1.835f, 1.2f, -1.9f), 270f);
            Socket(moveis, m, new Vector3(-10.5f, 1.15f, 4.84f), 180f);
            Socket(moveis, m, new Vector3(-6.2f, 1.15f, 4.84f), 180f);
            Socket(moveis, m, new Vector3(-2.2f, 0.3f, 4.84f), 180f);
            Socket(moveis, m, new Vector3(-11.84f, 0.3f, 1.2f), 90f);
            Switch(moveis, m, new Vector3(-5.35f, 1.2f, 4.84f), 180f);

            CeilingLamp(moveis, CeilingLampKitchenName, KitchenLampPos);
            CeilingLamp(moveis, CeilingLampLivingName, LivingLampPos);

            // Canto da antiga escada (nordeste da sala): aparador com espelho, quadro e vaso
            Loc01Props.Place("drawer_cabinet", moveis, SideboardName, new Vector3(0.4f, 0f, 4.5f), 180f, 1.3f, true);
            Loc01Props.Place("ornate_mirror_01", moveis, "EspelhoSala", new Vector3(0.4f, 1.45f, 4.83f), 180f, 0.8f);
            Loc01Props.Place("ceramic_vase_03", moveis, "VasoAparador", new Vector3(0.4f, 1.3f, 4.5f), 0f, 0.3f);
            Loc01Props.Place("hanging_picture_frame_02", moveis, "QuadroSala", new Vector3(-0.9f, 1.7f, 4.83f), 180f, 0.5f);
        }

        /// <summary>Batente branco de um vão: duas ombreiras e a travessa de cima. 'alongZ' = vão na parede leste (ao longo de Z).</summary>
        static void Frame(Transform parent, Loc01Materials m, string name, Vector3 c, bool alongZ, float opening, float height)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                var pos = alongZ ? new Vector3(c.x, height / 2f, c.z + i * (opening / 2f + 0.04f)) : new Vector3(c.x + i * (opening / 2f + 0.04f), height / 2f, c.z);
                var size = alongZ ? new Vector3(0.36f, height, 0.08f) : new Vector3(0.08f, height, 0.36f);
                Loc01Util.Box(name, parent, pos, size, m.White, false, false);
            }
            if (height > Loc01Util.CutHeight + 0.1f)
            {
                var pos = new Vector3(c.x, height + 0.04f, c.z);
                var size = alongZ ? new Vector3(0.36f, 0.08f, opening + 0.16f) : new Vector3(opening + 0.16f, 0.08f, 0.36f);
                Loc01Util.Box(name + "Travessa", parent, pos, size, m.White, false, false);
            }
        }

        /// <summary>Interruptor de parede: placa branca e tecla. 'yaw' = direção para onde a placa olha (0 = +Z).</summary>
        public static void Switch(Transform parent, Loc01Materials m, Vector3 wallPoint, float yaw)
        {
            var g = P.At(parent, "Interruptor", wallPoint.x, wallPoint.y, wallPoint.z, yaw);
            Loc01Util.Box("Placa", g, new Vector3(0f, 0f, 0.008f), new Vector3(0.085f, 0.125f, 0.016f), m.White, false, false);
            Loc01Util.Box("Tecla", g, new Vector3(0f, 0.01f, 0.019f), new Vector3(0.035f, 0.055f, 0.01f), m.Plaster, false, false);
        }

        /// <summary>Tomada de parede: placa branca com dois furos escuros.</summary>
        public static void Socket(Transform parent, Loc01Materials m, Vector3 wallPoint, float yaw)
        {
            var g = P.At(parent, "Tomada", wallPoint.x, wallPoint.y, wallPoint.z, yaw);
            Loc01Util.Box("Placa", g, new Vector3(0f, 0f, 0.008f), new Vector3(0.085f, 0.085f, 0.016f), m.White, false, false);
            foreach (float x in new[] { -0.012f, 0.012f })
                Loc01Util.Box("Furo", g, new Vector3(x, 0f, 0.0165f), new Vector3(0.008f, 0.02f, 0.004f), m.Black, false, false);
        }

        /// <summary>Luminária de teto do Poly Haven, pendurada no forro (y=3); sem sombra própria para não tapar a lâmpada.</summary>
        static void CeilingLamp(Transform parent, string name, Vector3 pos)
        {
            Loc01Props.NoShadows(Loc01Props.Place("modern_ceiling_lamp_01", parent, name, pos, 0f, 0.5f));
        }
    }
}
