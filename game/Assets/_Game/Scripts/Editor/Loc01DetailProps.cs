using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Distintivo (carteira de couro aberta, brasão dourado em relevo e identidade funcional) e celular (tela de bloqueio)
    /// da mesa de centro. As texturas são desenhadas (Tex/distintivo.png, brasao.png, celular_tela.png).
    /// No close (examine.Open com giro de -70 graus em X) o +Z local fica para cima na tela e +X para a direita.
    /// </summary>
    public static class Loc01DetailProps
    {
        public const string BadgeCrestName = "Brasao";
        public const string PhoneScreenName = "Tela";
        public const string AuraName = "AuraBrilho";
        public const string SetaName = "SetaSelecao";
        public const float SetaW = 0.09f, SetaH = 0.075f;
        public const float BadgeW = 0.2f, BadgeD = 0.14f, BadgeT = 0.012f;
        public const float PhoneW = 0.07f, PhoneD = 0.14f;

        public static void BuildBadge(Transform g, Loc01Materials m)
        {
            var leather = Loc01Materials.Single("M_Loc01_Distintivo_Couro", "distintivo.png", Color.white, 1f, 0.35f);
            var side = Loc01Materials.Plain("M_Loc01_Distintivo_Borda", new Color(0.05f, 0.05f, 0.05f), 0.4f);
            Loc01Util.Box("Carteira", g, new Vector3(0f, BadgeT / 2f, 0f), new Vector3(BadgeW, BadgeT, BadgeD), side);
            Quad("Face", g, new Vector3(0f, BadgeT + 0.0004f, 0f), new Vector2(BadgeW, BadgeD), leather);

            var gold = Loc01Materials.Single("M_Loc01_Brasao", "brasao.png", Color.white, 1f, 0.55f, 0.5f);
            var rim = Loc01Materials.Plain("M_Loc01_BrasaoBorda", new Color(0.4f, 0.27f, 0.06f), 0.4f, 0.5f);
            float cx = BadgeW * 0.25f;
            var rimGo = ShieldMesh("BrasaoBorda", g, new Vector3(cx, BadgeT + 0.002f, 0f), 0.088f, 0.1f, 1.1f, rim);
            rimGo.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            ShieldMesh(BadgeCrestName, g, new Vector3(cx, BadgeT + 0.005f, 0f), 0.088f, 0.1f, 1f, gold);
        }

        public static void BuildPhone(Transform g, Loc01Materials m)
        {
            var body = Loc01Materials.Plain("M_Loc01_CelularCorpo", new Color(0.04f, 0.04f, 0.05f), 0.6f, 0.3f);
            Loc01Util.Box("Corpo", g, new Vector3(0f, 0.006f, 0f), new Vector3(0.08f, 0.012f, 0.16f), body);
            // Tela de bloqueio acesa: textura na cor base e na emissão (leve), sem passar pelo PulseGlow
            var screen = Loc01Materials.Single("M_Loc01_CelularTela", "celular_tela.png", Color.white, 1f, 0.7f);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Loc01Materials.TexDir + "/celular_tela.png");
            screen.EnableKeyword("_EMISSION");
            screen.SetTexture("_EmissionMap", tex);
            screen.SetColor("_EmissionColor", new Color(0.7f, 0.7f, 0.7f));
            screen.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            EditorUtility.SetDirty(screen);
            var q = Quad(PhoneScreenName, g, new Vector3(0f, 0.0125f, 0f), new Vector2(PhoneW, PhoneD), screen);
            q.AddComponent<Game.Props.GlowIgnore>();
        }

        /// <summary>Halo (quad com gradiente radial, alfa) atrás do objeto; o PulseGlow gira para a câmera e pulsa.</summary>
        public static Transform BuildAura(Transform target, float size, float y)
        {
            var mat = Loc01Util.GetMaterial("M_Loc01_AuraBrilho", Loc01Materials.TexDir + "/aura_brilho.png", Color.white, Vector2.one, 0f);
            var shader = Shader.Find("Game/AuraBrilho");
            if (shader != null && mat.shader != shader) mat.shader = shader;
            mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Loc01Materials.TexDir + "/aura_brilho.png");
            mat.renderQueue = 3000;
            mat.SetColor("_Color", new Color(1f, 0.9f, 0.55f, 0.9f));
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = AuraName;
            go.transform.SetParent(target, false);
            go.transform.localPosition = new Vector3(0f, y, 0f);
            go.transform.localScale = Vector3.one * size;
            Object.DestroyImmediate(go.GetComponent<MeshCollider>());
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            go.AddComponent<Game.Props.GlowIgnore>();
            EditorUtility.SetDirty(mat);
            return go.transform;
        }

        /// <summary>Setinha creme/dourada apontando para baixo (uma só na cena), sem sombra nem collider; começa escondida.</summary>
        public static Game.Props.SetaSelecao BuildSeta(Transform root)
        {
            var mat = Loc01Materials.Plain("M_Loc01_SetaSelecao", Color.white, 0f);
            var shader = Shader.Find("Game/SetaSelecao");
            if (shader != null && mat.shader != shader) mat.shader = shader;
            mat.renderQueue = 3010; // depois do halo (3000), para ele não lavar a setinha
            mat.SetColor("_Color", new Color(1f, 0.86f, 0.52f, 1f));
            EditorUtility.SetDirty(mat);

            // origem na ponta de baixo; plano XY (o componente vira para a câmera)
            var mesh = new Mesh { name = SetaName + "_Malha" };
            mesh.SetVertices(new List<Vector3> { Vector3.zero, new Vector3(-SetaW / 2f, SetaH, 0f), new Vector3(SetaW / 2f, SetaH, 0f) });
            mesh.SetTriangles(new[] { 0, 1, 2 }, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var go = new GameObject(SetaName);
            go.transform.SetParent(root, false); // fora dos objetos da mesa: não vai junto na cópia do close
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.enabled = false;
            return go.AddComponent<Game.Props.SetaSelecao>();
        }

        /// <summary>Quad deitado (normal +Y): u para +X e v para +Z, tamanho em metros.</summary>
        static GameObject Quad(string name, Transform parent, Vector3 pos, Vector2 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            Object.DestroyImmediate(go.GetComponent<MeshCollider>());
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            go.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        /// <summary>Escudo (contorno igual ao da textura brasao.png) como malha plana virada para cima; 'grow' amplia em volta do centro.</summary>
        static GameObject ShieldMesh(string name, Transform parent, Vector3 pos, float width, float height, float grow, Material mat)
        {
            var pts = new List<Vector2> { new Vector2(0.05f, 1f), new Vector2(0.28f, 0.965f), new Vector2(0.5f, 0.99f), new Vector2(0.72f, 0.965f), new Vector2(0.95f, 1f), new Vector2(0.95f, 0.55f) };
            for (int i = 1; i <= 24; i++) { float s = i / 24f * Mathf.PI / 2f; pts.Add(new Vector2(0.5f + 0.45f * Mathf.Cos(s), 0.55f * (1f - Mathf.Sin(s)))); }
            for (int i = 1; i <= 24; i++) { float s = i / 24f * Mathf.PI / 2f; pts.Add(new Vector2(0.5f - 0.45f * Mathf.Sin(s), 0.55f * (1f - Mathf.Cos(s)))); }
            pts.Add(new Vector2(0.05f, 0.55f));

            var verts = new List<Vector3> { new Vector3(0f, 0f, 0f) };
            var uvs = new List<Vector2> { new Vector2(0.5f, 0.5f) };
            foreach (var p in pts)
            {
                verts.Add(new Vector3((p.x - 0.5f) * width * grow, 0f, (p.y - 0.5f) * height * grow));
                uvs.Add(p);
            }
            var tris = new List<int>();
            for (int i = 1; i <= pts.Count; i++)
            {
                int a = i, b = i % pts.Count + 1;
                // normal (cross) tem que apontar para +Y
                if (Vector3.Cross(verts[a] - verts[0], verts[b] - verts[0]).y > 0f) { tris.Add(0); tris.Add(a); tris.Add(b); }
                else { tris.Add(0); tris.Add(b); tris.Add(a); }
            }
            var mesh = new Mesh { name = name + "_Malha" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }
    }
}
