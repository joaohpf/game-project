using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Planta da Loc01 em metros (x = leste, z = norte, Unity). Fonte única das medidas: builders e testes leem daqui,
    /// e o que o jogo precisa em execução o builder grava na cena.
    /// Casco: eixos das paredes x -8..2 e z -3,5..3,5. A parede leste (x = 2) não mudou de lugar, para o quintal continuar igual.
    /// </summary>
    public static class Loc01Plan
    {
        // ---------- Casco (eixos das paredes do térreo) ----------
        public const float WestX = -8f, EastX = 2f, FrontZ = -3.5f, BackZ = 3.5f;
        public const float HalfWall = 0.15f;
        public const float Width = EastX - WestX, Depth = BackZ - FrontZ;
        public const float CenterX = (WestX + EastX) / 2f, CenterZ = (FrontZ + BackZ) / 2f;
        // faces internas do térreo
        public const float InWest = WestX + HalfWall, InEast = EastX - HalfWall, InSouth = FrontZ + HalfWall, InNorth = BackZ - HalfWall;
        public const float FrontFaceZ = FrontZ - HalfWall; // face externa da frente

        // ---------- Aberturas do térreo ----------
        public const float EastDoorWidth = 2.0f;   // centrada em z = 0
        public const float FrontDoorX = -2.6f, FrontDoorWidth = 1.1f;
        public const float KitchenWindowX = -5f, LivingWindowX = 0.2f, FrontWindowWidth = 1.6f;
        public const float WestWindowZ = 2.25f, WestWindowWidth = 1.4f;
        public const float KitchenLivingX = -2.1f; // divisa cozinha/sala (piso e passo do prólogo)

        // ---------- Escada ----------
        public const float StairCenterX = -7.2f, StairStartZ = -2.45f, StairWidth = 1.0f;

        // ---------- Cozinha (parede norte, de oeste para leste) ----------
        public const float FridgeX = -6.3f, FridgeZ = InNorth - 0.55f;
        public const float CounterZ = InNorth - 0.35f;       // eixo dos balcões (0,7 m de fundo)
        public const float WestCounterX = -5.425f, WestCounterWidth = 0.75f;
        public const float SinkX = -4.5f, SinkWidth = 1.1f;
        public const float StoveX = -3.475f;
        public const float EastCounterX = -2.6f, EastCounterWidth = 0.8f;
        public const float TableX = -4.2f, TableZ = -0.6f;
        public static readonly Vector3 FridgeTarget = new Vector3(FridgeX, 0f, 2.05f);
        public static readonly Vector3 DanielStart = new Vector3(-4.6f, 0.03f, 1.5f);

        // ---------- Sala ----------
        public const float TvX = -0.8f, TvStandWidth = 1.8f;
        public const float BookshelfX = 1.1f;
        public const float SofaX = 0.2f;
        public const float CoffeeTableX = 0.2f, CoffeeTableZ = -1.1f;
        public const float RugWidth = 2.6f, RugDepth = 2.0f;

        public static readonly Vector3 KitchenLamp = new Vector3(-4.4f, 2.5f, 0.6f);
        public static readonly Vector3 LivingLamp = new Vector3(0f, 2.5f, -0.3f);

        // ---------- 2º andar ----------
        public const float UpInWest = WestX + 0.3f, UpInEast = EastX - 0.3f, UpInSouth = FrontZ + 0.4f, UpInNorth = BackZ - 0.4f;
        public const float UpperWestX = UpInWest - HalfWall, UpperEastX = UpInEast + HalfWall;   // eixos das paredes externas
        public const float UpperSouthZ = UpInSouth - HalfWall, UpperNorthZ = UpInNorth + HalfWall;
        public const float PartitionThickness = 0.12f;
        // corredor no meio (x); ao norte o quarto do casal e o do bebê, ao sul o banheiro e o escritório; hall da escada a noroeste
        public const float CorridorSouthZ = -0.71f, CorridorNorthZ = 0.51f; // eixos das divisórias com as portas
        public const float LandingWallX = -6.64f;   // divisória junto do vão da escada (banheiro)
        public const float BathStudyX = -3.76f, BedroomWestX = -5.54f, NurseryWestX = -1.55f;
        public const float BedroomDoorX = -2.15f, NurseryDoorX = 0.1f, BathroomDoorX = -4.6f, StudyDoorX = -2.75f;
        const float Half = PartitionThickness / 2f;
        // cômodos pelas faces internas (Rect: x e y = z)
        public static Rect Bathroom => Rect.MinMaxRect(LandingWallX + Half, UpInSouth, BathStudyX - Half, CorridorSouthZ - Half);
        public static Rect Study => Rect.MinMaxRect(BathStudyX + Half, UpInSouth, UpInEast, CorridorSouthZ - Half);
        public static Rect Bedroom => Rect.MinMaxRect(BedroomWestX + Half, CorridorNorthZ + Half, NurseryWestX - Half, UpInNorth);
        public static Rect Nursery => Rect.MinMaxRect(NurseryWestX + Half, CorridorNorthZ + Half, UpInEast, UpInNorth);
        public static Rect Corridor => Rect.MinMaxRect(LandingWallX + Half, CorridorSouthZ + Half, UpInEast, CorridorNorthZ - Half);
        public static Rect Hall => Rect.MinMaxRect(UpInWest, CorridorNorthZ - Half, BedroomWestX - Half, UpInNorth);

        // ---------- Câmera: o que encosta nas paredes do fundo (norte e oeste) nunca fica transparente ----------
        public const float FaderBackZ = InNorth - 0.9f, FaderBackX = InWest + 0.5f;
    }
}
