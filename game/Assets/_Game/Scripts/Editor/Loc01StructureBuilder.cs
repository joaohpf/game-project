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
            const float w = Loc01Plan.WestX, e = Loc01Plan.EastX, back = Loc01Plan.BackZ, cx = Loc01Plan.CenterX;
            const float door = Loc01Plan.EastDoorWidth;
            const float outer = back + Loc01Plan.HalfWall;   // face externa norte
            const float side = outer - door / 2f;            // cada trecho da parede leste
            const float sideZ = (outer + door / 2f) / 2f;

            var floors = Loc01Util.Group("Pisos", root);
            const float split = Loc01Plan.KitchenLivingX;
            Loc01Util.Box(FloorKitchenName, floors, new Vector3((w + split) / 2f, -0.05f, 0f), new Vector3(split - w, 0.1f, Loc01Plan.Depth), m.Kitchen, true, false);
            Loc01Util.Box(FloorLivingName, floors, new Vector3((split + e) / 2f, -0.05f, 0f), new Vector3(e - split, 0.1f, Loc01Plan.Depth), m.Living, true, false);

            var walls = Loc01Util.Group("Paredes", root);
            float h = Loc01Util.WallHeight, t = Loc01Util.WallThickness;
            Loc01Util.Box(WallWestName, walls, new Vector3(w, h / 2f, 0f), new Vector3(t, h, Loc01Plan.Depth + t), m.Wall, true);
            Loc01Util.Box(WallNorthName, walls, new Vector3(cx, h / 2f, back), new Vector3(Loc01Plan.Width + t, h, t), m.Wall, true);

            // Parede leste com vão de porta e verga a 2,25 m; maciça aqui, sem trigger
            var east = Loc01Util.Group("ParedesLeste", walls);
            Loc01Util.Box(WallEastNorthName, east, new Vector3(e, h / 2f, sideZ), new Vector3(t, h, side), m.Wall, true);
            Loc01Util.Box(WallEastSouthName, east, new Vector3(e, h / 2f, -sideZ), new Vector3(t, h, side), m.Wall, true);
            Loc01Util.Box(WallEastLintelName, east, new Vector3(e, 2.625f, 0f), new Vector3(t, 0.75f, door), m.Wall, true);
            Loc01Util.Box("SoleiraPorta", walls, new Vector3(e, 0.015f, 0f), new Vector3(0.5f, 0.03f, door), m.Living, false, false);

            // Versão cortada da parede leste (sem colisão): o mesmo reboco, tampa mais escura e rodapé
            var low = Loc01Util.Group(WallEastLowName, walls);
            Loc01Util.CutWall(low, "LesteBaixaNorte", e, sideZ, t, side, 0f, m);
            Loc01Util.CutWall(low, "LesteBaixaSul", e, -sideZ, t, side, 0f, m);
            var skirt = new Vector3(0.1f, 0.2f, side - 0.05f);
            Loc01Util.Box("RodapeLesteBaixoNorte", low, new Vector3(e - 0.2f, 0.1f, sideZ), skirt, m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteBaixoSul", low, new Vector3(e - 0.2f, 0.1f, -sideZ), skirt, m.Skirting, false, false);

            // Rodapé claro em todas as paredes de dentro
            Loc01Util.Box("RodapeOeste", walls, new Vector3(w + 0.2f, 0.1f, 0f), new Vector3(0.1f, 0.2f, Loc01Plan.Depth), m.Skirting, false, false);
            Loc01Util.Box("RodapeNorte", walls, new Vector3(cx, 0.1f, back - 0.2f), new Vector3(Loc01Plan.Width, 0.2f, 0.1f), m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteNorte", east, new Vector3(e - 0.2f, 0.1f, sideZ), skirt, m.Skirting, false, false);
            Loc01Util.Box("RodapeLesteSul", east, new Vector3(e - 0.2f, 0.1f, -sideZ), skirt, m.Skirting, false, false);

            return new Result { EastWallVisual = east.gameObject, EastWallLow = low.gameObject };
        }
    }
}
