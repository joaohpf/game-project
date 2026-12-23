using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Conteúdo da geladeira (filhos do grupo dela, sem colisão): 3 vinagretes e 1 maionese (a fala do Daniel),
    /// mais coisas de churrasco: cervejas, refrigerantes, carne embalada, ovos e frutas.
    /// Prateleiras (topos): piso 0,12; 0,4575; 0,8075; 1,1575. Em Godot z: positivo = frente (porta).
    /// </summary>
    public static class Loc01FridgeContents
    {
        public const string ContentName = "Conteudo";
        const float Floor = 0.12f, Shelf1 = 0.4575f, Shelf2 = 0.8075f, Shelf3 = 1.1575f;

        public static void Build(Transform fridge, Loc01Materials m)
        {
            var g = Loc01Util.Group(ContentName, fridge);
            var vinagrete = Loc01Materials.Single("M_Loc01_Vinagrete", "vinagrete.png", Color.white, 1f, 0.5f);
            var glass = Loc01Materials.Plain("M_Loc01_PoteVidro", new Color(0.8f, 0.9f, 0.9f), 0.9f);
            var redLid = Loc01Materials.Plain("M_Loc01_TampaVermelha", new Color(0.75f, 0.12f, 0.1f), 0.5f);
            var mayo = Loc01Materials.Plain("M_Loc01_Maionese", new Color(0.97f, 0.93f, 0.75f), 0.4f);
            var yellowLid = Loc01Materials.Plain("M_Loc01_TampaAmarela", new Color(0.95f, 0.78f, 0.15f), 0.5f);
            var blue = Loc01Materials.Plain("M_Loc01_RotuloAzul", new Color(0.12f, 0.25f, 0.6f), 0.4f);

            // Prateleira de cima: 3 potes de vinagrete (pote de vidro com tampa) e a maionese
            for (int i = 0; i < 3; i++)
            {
                float x = -0.32f + i * 0.125f;
                P.Cyl(g, "VinagretePote" + (i + 1) + "_Vidro", x, Shelf3 + 0.052f, 0.08f, 0.054f, 0.104f, glass);
                P.Cyl(g, "Vinagrete" + (i + 1), x, Shelf3 + 0.048f, 0.08f, 0.05f, 0.096f, vinagrete);
                P.Cyl(g, "VinagreteTampa" + (i + 1), x, Shelf3 + 0.112f, 0.08f, 0.056f, 0.02f, redLid);
            }
            P.Cyl(g, "Maionese", 0.14f, Shelf3 + 0.04f, 0.08f, 0.048f, 0.08f, mayo);
            P.Cyl(g, "MaioneseRotulo", 0.14f, Shelf3 + 0.04f, 0.08f, 0.049f, 0.035f, blue);
            P.Cyl(g, "MaioneseTampa", 0.14f, Shelf3 + 0.09f, 0.08f, 0.05f, 0.02f, yellowLid);

            // Prateleira do meio: cervejas (a do Daniel fica em x 0,12) e carne embalada
            var beer = Loc01Util.GetMaterial("M_Cerveja", null, new Color(0.32f, 0.17f, 0.05f), Vector2.one, 0.6f);
            for (int i = 0; i < 3; i++)
            {
                float x = 0.2f + i * 0.07f;
                P.Cyl(g, "CervejaExtra" + (i + 1), x, Shelf2 + 0.09f, 0.15f, 0.032f, 0.18f, beer);
                P.Cyl(g, "CervejaExtraGargalo" + (i + 1), x, Shelf2 + 0.225f, 0.15f, 0.014f, 0.09f, beer);
                P.Cyl(g, "CervejaExtraTampa" + (i + 1), x, Shelf2 + 0.275f, 0.15f, 0.017f, 0.012f, m.Gold);
            }
            var meat = Loc01Materials.Single("M_Loc01_Carne", "carne.png", Color.white, 0.2f, 0.45f);
            for (int i = 0; i < 2; i++)
            {
                float y = Shelf2 + 0.01f + i * 0.045f;
                P.GBox(g, "CarneBandeja" + (i + 1), -0.22f, y, 0.06f, 0.26f, 0.02f, 0.18f, m.White);
                P.GBox(g, "CarneEmbalada" + (i + 1), -0.22f, y + 0.02f, 0.06f, 0.23f, 0.03f, 0.15f, meat);
            }

            // Prateleira de baixo: refrigerantes, ovos e frutas
            var cola = Loc01Materials.Plain("M_Loc01_Refri_Cola", new Color(0.12f, 0.05f, 0.03f), 0.8f);
            var orange = Loc01Materials.Plain("M_Loc01_Refri_Laranja", new Color(0.95f, 0.5f, 0.1f), 0.8f);
            var green = Loc01Materials.Plain("M_Loc01_Refri_Limao", new Color(0.55f, 0.8f, 0.25f), 0.8f);
            var soda = new[] { cola, orange, green };
            for (int i = 0; i < 3; i++)
            {
                float x = -0.33f + i * 0.1f;
                P.Cyl(g, "Refrigerante" + (i + 1), x, Shelf1 + 0.13f, 0.1f, 0.043f, 0.26f, soda[i]);
                P.Cyl(g, "RefrigeranteGargalo" + (i + 1), x, Shelf1 + 0.28f, 0.1f, 0.02f, 0.05f, soda[i]);
                P.Cyl(g, "RefrigeranteTampa" + (i + 1), x, Shelf1 + 0.31f, 0.1f, 0.022f, 0.02f, m.White);
                P.Cyl(g, "RefrigeranteRotulo" + (i + 1), x, Shelf1 + 0.13f, 0.1f, 0.044f, 0.09f, m.White);
            }
            var carton = Loc01Materials.Plain("M_Loc01_CartelaOvos", new Color(0.75f, 0.68f, 0.52f), 0.2f);
            var egg = Loc01Materials.Plain("M_Loc01_Ovo", new Color(0.95f, 0.88f, 0.75f), 0.5f);
            P.GBox(g, "CartelaOvos", 0.02f, Shelf1 + 0.025f, 0.12f, 0.2f, 0.05f, 0.1f, carton);
            for (int i = 0; i < 6; i++)
                Sphere(g, "Ovo" + (i + 1), 0.02f - 0.075f + (i % 3) * 0.075f, Shelf1 + 0.055f, 0.12f + (i / 3 == 0 ? -0.025f : 0.025f), 0.036f, 0.045f, egg);
            var orangeFruit = Loc01Materials.Plain("M_Loc01_Laranja", new Color(0.95f, 0.5f, 0.08f), 0.5f);
            var apple = Loc01Materials.Plain("M_Loc01_Maca", new Color(0.75f, 0.1f, 0.1f), 0.6f);
            for (int i = 0; i < 3; i++) Sphere(g, "Laranja" + (i + 1), 0.22f + i * 0.065f, Shelf1 + 0.035f, 0.05f, 0.07f, 0.07f, orangeFruit);
            for (int i = 0; i < 2; i++) Sphere(g, "Maca" + (i + 1), 0.25f + i * 0.07f, Shelf1 + 0.035f, 0.17f, 0.07f, 0.07f, apple);

            // Gaveta de baixo: repolho e tomates
            Sphere(g, "Repolho", -0.2f, Floor + 0.09f, 0.1f, 0.18f, 0.18f, Loc01Materials.Plain("M_Loc01_Repolho", new Color(0.5f, 0.75f, 0.35f), 0.4f));
            var tomato = Loc01Materials.Plain("M_Loc01_Tomate", new Color(0.8f, 0.12f, 0.08f), 0.6f);
            for (int i = 0; i < 3; i++) Sphere(g, "Tomate" + (i + 1), 0.1f + i * 0.075f, Floor + 0.035f, 0.1f, 0.07f, 0.07f, tomato);

        }

        static void Sphere(Transform parent, string name, float x, float y, float gz, float diameter, float height, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, -gz);
            go.transform.localScale = new Vector3(diameter, height, diameter);
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<SphereCollider>());
        }
    }
}
