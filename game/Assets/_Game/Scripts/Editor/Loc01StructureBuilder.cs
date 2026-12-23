using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Pisos e paredes do térreo (planta do estrutura.tscn do Godot), sem a divisória cozinha/sala.
    /// A parede leste tem duas versões: a inteira (por fora) e a cortada a 1 m (por dentro), com o mesmo reboco.
    /// </summary>
    public static class Loc01StructureBuilder
    {
        public const string FloorKitchenName = "PisoCozinha";
        public const string FloorLivingName = "PisoSala";
        public const string WallNorthName = "ParedeNorte";
        public const string WallWestName = "ParedeOeste";
        public const string WallEastNorthName = "ParedeLesteNorte";
        public const string WallEastSouthName = "ParedeLesteSul";
        public const string WallEastLintelName = "VergaLeste";
        public const string WallEastLowName = "ParedeLesteBaixa"; // só visual, aparece quando o Daniel está dentro
        public const string DividerName = "Divisoria";

        public class Result
        {
            public GameObject EastWallVisual; // pai das paredes leste inteiras (escondidas por dentro)
            public GameObject EastWallLow;    // versão cortada a 1 m, só renderers
        }

        public static Result Build(Transform root, Loc01Materials m)
        {
            var floors = Loc01Util.Group("Pisos", root);
            Loc01Util.Box(FloorKitchenName, floors, new Vector3(-8.5f, -0.05f, 0f), new Vector3(7f, 0.1f, 10f), m.Kitchen, true, false);
            Loc01Util.Box(FloorLivingName, floors, new Vector3(-1.5f, -0.05f, 0f), new Vector3(7f, 0.1f, 10f), m.Living, true, false);

            var walls = Loc01Util.Group("Paredes", root);
            float h = Loc01Util.WallHeight;
            Loc01Util.Box(WallWestName, walls, new Vector3(-12f, 1.5f, 0f), new Vector3(0.3f, h, 10.3f), m.Wall, true);
            Loc01Util.Box(WallNorthName, walls, new Vector3(-5f, 1.5f, 5f), new Vector3(14.3f, h, 0.3f), m.Wall, true);

            // Parede leste (x=2) com vão de porta de 3,2 m e verga a 2,25 m; maciça aqui, sem trigger
            var east = Loc01Util.Group("ParedesLeste", walls);
            Loc01Util.Box(WallEastNorthName, east, new Vector3(2f, 1.5f, 3.375f), new Vector3(0.3f, h, 3.55f), m.Wall, true);
            Loc01Util.Box(WallEastSouthName, east, new Vector3(2f, 1.5f, -3.375f), new Vector3(0.3f, h, 3.55f), m.Wall, true);
            Loc01Util.Box(WallEastLintelName, east, new Vector3(2f, 2.625f, 0f), new Vector3(0.3f, 0.75f, 3.2f), m.Wall, true);
            Loc01Util.Box("SoleiraPorta", walls, new Vector3(2f, 0.015f, 0f), new Vector3(0.5f, 0.03f, 3.2f), m.Living, false, false);

            // Versão cortada da parede leste (sem colisão): o mesmo reboco, tampa mais escura e rodapé
            var low = Loc01Util.Group(WallEastLowName, walls);
            Loc01Util.CutWall(low, "LesteBaixaNorte", 2f, 3.375f, 0.3f, 3.55f, 0f, m);
            Loc01Util.CutWall(low, "LesteBaixaSul", 2f, -3.375f, 0.3f, 3.55f, 0f, m);
            Loc01Util.Box("RodapeLesteBaixoNorte", low, new Vector3(1.8f, 0.1f, 3.375f), new Vector3(0.1f, 0.2f, 3.5f), m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteBaixoSul", low, new Vector3(1.8f, 0.1f, -3.375f), new Vector3(0.1f, 0.2f, 3.5f), m.Skirting, false, false);

            // Rodapé claro em todas as paredes de dentro
            Loc01Util.Box("RodapeOeste", walls, new Vector3(-11.8f, 0.1f, 0f), new Vector3(0.1f, 0.2f, 10f), m.Skirting, false, false);
            Loc01Util.Box("RodapeNorte", walls, new Vector3(-5f, 0.1f, 4.8f), new Vector3(14f, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteNorte", east, new Vector3(1.8f, 0.1f, 3.375f), new Vector3(0.1f, 0.2f, 3.5f), m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteSul", east, new Vector3(1.8f, 0.1f, -3.375f), new Vector3(0.1f, 0.2f, 3.5f), m.Skirting, false, false);

            return new Result { EastWallVisual = east.gameObject, EastWallLow = low.gameObject };
        }
    }
}
