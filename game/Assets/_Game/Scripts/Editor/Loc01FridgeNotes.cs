using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Bilhetes na porta de cima da geladeira (que não abre), do lado de fora, virados para o sul: post-it amarelo com a lista,
    /// cartão de visita da Tecnomassey e post-it rosa da conta de luz, presos com ímãs. Quads finos sem colisão e sem sombra.
    /// São filhos do pivô da porta de cima (PivotePortaSuperior, na dobradiça x -0,43 / z -0,405 da geladeira): no espaço do pivô a porta
    /// vai de x 0..0,86, y 1,25..1,85 e a face da frente fica em z -0,01.
    /// </summary>
    public static class Loc01FridgeNotes
    {
        public const string GroupName = "Bilhetes";
        public const string ListName = "BilheteLista";
        public const string CardName = "CartaoTecnomassey";
        public const string BillName = "BilheteLuz";
        const float FrontZ = -0.0135f; // 3,5 mm à frente da face da porta (z -0,01 no pivô): sem z-fighting
        const float HingeX = 0.43f;    // x da geladeira -> x do pivô

        public static void Build(Transform hinge)
        {
            foreach (var f in new[] { "bilhete_lista.png", "bilhete_luz.png", "cartao_tecnomassey.png" })
                AssetDatabase.ImportAsset(Loc01Materials.TexDir + "/" + f);
            var g = Loc01Util.Group(GroupName, hinge);

            Note(g, ListName, "bilhete_lista.png", -0.26f, 1.55f, 0.14f, 0.1575f, 2f);
            Note(g, CardName, "cartao_tecnomassey.png", 0f, 1.34f, 0.11f, 0.0634f, -1.5f);
            Note(g, BillName, "bilhete_luz.png", 0.07f, 1.66f, 0.1f, 0.1f, -3f);

            var colors = new[] { new Color(0.85f, 0.15f, 0.15f), new Color(0.15f, 0.4f, 0.85f), new Color(0.2f, 0.65f, 0.3f) };
            Magnet(g, "Ima1", colors[0], -0.26f, 1.615f);   // topo da lista
            Magnet(g, "Ima2", colors[1], 0f, 1.34f);        // centro do cartão
            Magnet(g, "Ima3", colors[2], 0.07f, 1.70f);     // topo do bilhete da luz
        }

        static void Note(Transform parent, string name, string file, float x, float y, float w, float h, float tilt)
        {
            var mat = Loc01Materials.Single("M_Loc01_" + name, file, Color.white, 1f, 0.2f);
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x + HingeX, y, FrontZ);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            go.transform.localScale = new Vector3(w, h, 1f);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.DestroyImmediate(go.GetComponent<MeshCollider>());
        }

        static void Magnet(Transform parent, string name, Color color, float x, float y)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x + HingeX, y, FrontZ - 0.004f);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(0.024f, 0.004f, 0.024f);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = Loc01Materials.Plain("M_Loc01_Ima_" + ColorUtility.ToHtmlStringRGB(color), color, 0.6f);
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.DestroyImmediate(go.GetComponent<CapsuleCollider>());
            Object.DestroyImmediate(go.GetComponent<Collider>());
        }
    }
}
