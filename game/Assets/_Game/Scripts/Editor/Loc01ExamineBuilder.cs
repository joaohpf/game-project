using Game.Examine;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Sistema de examinar (MEC-03, ExamineView): o objeto da cena é copiado para a frente da câmera. Aqui ficam o componente,
    /// a luz de examinar (quente, suave, desligada até abrir) e o protótipo 3D da foto: cartão fino com borda, frente com a praia
    /// e verso com "México 2023" (arte provisória). Distintivo e Celular usam cópias dos próprios objetos da mesa.
    /// </summary>
    public static class Loc01ExamineBuilder
    {
        public const string ExamineName = "Exame";
        public const string KeyLightName = "LuzExame";
        public const string PhotoPrototypeName = "FotoExamePrototipo";
        // O close foi aprovado com FOV 32 a 3,2 m: com outra lente, a distância acompanha para o objeto ter o mesmo tamanho no mundo e na tela
        public const float ReferenceDistance = 3.2f, ReferenceFieldOfView = 32f;
        public const float CardWidth = 0.25f, CardHeight = 0.2f, CardThickness = 0.008f; // proporção 5:4 igual à imagem (1000x800)

        public class Result
        {
            public ExamineView View;
            public Transform PhotoPrototype;
        }

        public static Result Build(Transform parent, Camera cam, CanvasGroup vignette)
        {
            var go = new GameObject(ExamineName);
            go.transform.SetParent(parent, false);

            var lightGo = new GameObject(KeyLightName);
            lightGo.transform.SetParent(go.transform, false);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.82f, 0.58f);
            light.intensity = 7f;
            light.range = 9f;
            light.shadows = LightShadows.None;
            light.enabled = false;

            var view = go.AddComponent<ExamineView>();
            var so = new SerializedObject(view);
            so.FindProperty("viewCamera").objectReferenceValue = cam;
            so.FindProperty("keyLight").objectReferenceValue = light;
            so.FindProperty("vignette").objectReferenceValue = vignette;
            so.FindProperty("distance").floatValue = ReferenceDistance * Mathf.Tan(ReferenceFieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            so.ApplyModifiedPropertiesWithoutUndo();

            return new Result { View = view, PhotoPrototype = BuildPhoto(go.transform) };
        }

        static Transform BuildPhoto(Transform parent)
        {
            var front = Loc01Util.GetMaterial("M_Foto_Frente", Loc01PrologueArt.PhotoFront, Color.white, Vector2.one, 0.25f);
            var back = Loc01Util.GetMaterial("M_Foto_Verso", Loc01PrologueArt.PhotoBack, Color.white, Vector2.one, 0.15f);
            var edge = Loc01Util.GetMaterial("M_Foto_Borda", null, new Color(0.9f, 0.87f, 0.78f), Vector2.one, 0.1f);
            Loc01PrologueArt.ObjectTexture(Loc01PrologueArt.PhotoFront);
            Loc01PrologueArt.ObjectTexture(Loc01PrologueArt.PhotoBack);
            front.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Loc01PrologueArt.PhotoFront));
            back.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Loc01PrologueArt.PhotoBack));

            var g = Loc01Util.Group(PhotoPrototypeName, parent);
            Loc01Util.Box("Miolo", g, Vector3.zero, new Vector3(CardWidth, CardHeight, CardThickness), edge, false, false);
            Quad("Frente", g, new Vector3(0f, 0f, -CardThickness / 2f - 0.0002f), Quaternion.identity, front);          // o Quad padrão olha para -Z
            Quad("Verso", g, new Vector3(0f, 0f, CardThickness / 2f + 0.0002f), Quaternion.Euler(0f, 180f, 0f), back);
            g.gameObject.SetActive(false); // protótipo: o ExamineView copia e ativa a cópia
            return g;
        }

        static void Quad(string name, Transform parent, Vector3 pos, Quaternion rot, Material mat)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(parent, false);
            q.transform.localPosition = pos;
            q.transform.localRotation = rot;
            q.transform.localScale = new Vector3(CardWidth, CardHeight, 1f);
            var mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
}
