using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Modelos FBX do Poly Haven (CC0) em Art/Props/Loc01/&lt;id&gt;/. Na primeira vez gera materiais URP externos
    /// (Base + Normal) e liga no FBX; depois instancia o modelo num grupo, no tamanho pedido, com a base em y=0.
    /// </summary>
    public static class Loc01Props
    {
        public const string Dir = "Assets/_Game/Art/Props/Loc01";
        /// <summary>
        /// Direção (graus, 0 = +Z, 90 = +X) para onde a frente do modelo aponta com rotação 0 depois de importar.
        /// Padrão 0; ajustado por modelo depois de conferir a malha.
        /// </summary>
        static readonly Dictionary<string, float> FrontHeading = new Dictionary<string, float>();

        /// <summary>
        /// Modelos que o importador da Unity deixa deitados (o FBX vem com Z para cima e sem conversão de eixo):
        /// giram -90 graus em X para ficar em pé, com a frente (-Y do Blender) virada para +Z.
        /// Os demais (fogão, panela, serviço de chá, enciclopédias, almofadas, luminária, planta, relógio, criado-mudo, armários, balde) já vêm em pé:
        /// neles a malha fica num filho do FBX e a raiz não gira.
        /// </summary>
        static readonly HashSet<string> LyingModels = new HashSet<string>
        {
            "dining_chair_02", "jug_01", "wooden_cutting_board", "vintage_microwave", "brass_pan_01", "wooden_bowl_01",
            "wicker_basket_01", "ceramic_vase_02", "Sofa_01", "WoodenTable_01", "standing_picture_frame_01",
            "wooden_bookshelf_worn", "side_table_01", "hanging_picture_frame_01", "hanging_picture_frame_02",
            "ornate_mirror_01", "wooden_ladder_02", "cardboard_box_01", "rubber_duck_toy", "modern_ceiling_lamp_01", "ceramic_vase_03",
            // Quintal: os FBX de uma malha só vêm deitados (os de várias partes já vêm em pé)
            "plastic_monobloc_chair_01", "plastic_crate_02", "boombox", "small_lpg_tank", "trashbag", "cement_bag",
            "planter_pot_clay", "plastic_broom", "food_lime_01", "yellow_onion"
        };

        /// <summary>
        /// Instancia o modelo em um grupo novo. 'heading' é para onde a frente do móvel deve olhar (0 = +Z/norte, 90 = leste).
        /// 'height' é a altura real final em metros. 'baseY' sobe o grupo (ex.: coisa em cima da mesa).
        /// </summary>
        /// <param name="keepPart">Para FBX com várias peças/variações (arbustos, bola com LODs): só a peça cujo nome contém este texto fica visível.</param>
        public static Transform Place(string id, Transform parent, string name, Vector3 position, float heading, float height, bool collider = false, Material overrideMaterial = null, string keepPart = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath(id));
            var group = Loc01Util.Group(name, parent);
            group.localPosition = position;

            var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, group);
            model.name = id;
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = IsLying(id, model) ? Quaternion.Euler(-90f, 0f, 0f) : Quaternion.identity;
            if (keepPart != null) KeepOnly(model, keepPart);
            // 1) escala pela altura pedida, 2) base em y=0 e centro em x/z, 3) depois gira o grupo
            var b = Bounds(model);
            if (b.size.y > 0.0001f) model.transform.localScale *= height / b.size.y; // multiplica: o FBX pode já trazer escala (cm)
            b = Bounds(model);
            model.transform.position += new Vector3(group.position.x - b.center.x, group.position.y - b.min.y, group.position.z - b.center.z);
            if (overrideMaterial != null)
                foreach (var r in model.GetComponentsInChildren<Renderer>()) r.sharedMaterial = overrideMaterial;

            float front = FrontHeading.TryGetValue(id, out var f) ? f : 0f;
            group.localRotation = Quaternion.Euler(0f, heading - front, 0f);
            if (collider) Loc01Prims.FitCollider(group);
            return group;
        }

        /// <summary>FBX de uma malha só (MeshFilter na raiz) vem deitado: vale para a lista fixa e para os modelos novos (etapa 6).</summary>
        static bool IsLying(string id, GameObject model) => LyingModels.Contains(id) || model.GetComponent<MeshFilter>() != null;

        /// <summary>Desliga os renderers das outras peças do FBX (fora do cálculo de caixa e da sombra). Se nenhuma peça combinar, não mexe em nada.</summary>
        static void KeepOnly(GameObject model, string part)
        {
            var all = model.GetComponentsInChildren<Renderer>();
            bool any = false;
            foreach (var r in all) if (r.gameObject.name.Contains(part)) any = true;
            if (!any) return;
            foreach (var r in all) r.enabled = r.gameObject.name.Contains(part);
        }

        /// <summary>Tira a sombra do modelo (luminárias com a luz dentro da cúpula não podem bloquear a própria luz).</summary>
        public static Transform NoShadows(Transform model)
        {
            foreach (var r in model.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return model;
        }

        /// <summary>Cópia do material do modelo com outra cor (ex.: sofá verde). Usa as texturas Base + Normal do próprio modelo.</summary>
        public static Material Tinted(string id, string name, Color tint)
        {
            var mat = CreateMaterial(id, name);
            mat.SetColor("_BaseColor", tint);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Caixa que envolve todos os renderers (espaço do mundo).</summary>
        public static Bounds Bounds(GameObject go)
        {
            Bounds b = default;
            bool first = true;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled) continue; // peças desligadas (KeepOnly) ficam de fora
                if (first) { b = r.bounds; first = false; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }

        static string FbxPath(string id) => Dir + "/" + id + "/" + id + "_1k.fbx";

        /// <summary>
        /// Importa (síncrono) e liga todos os FBX de Dir a materiais URP externos, no começo do build.
        /// Assim os modelos novos funcionam já na primeira execução do builder.
        /// </summary>
        public static void PrepareAll()
        {
            AssetDatabase.Refresh();
            var ids = new List<string>();
            foreach (var folder in AssetDatabase.GetSubFolders(Dir)) ids.Add(Path.GetFileName(folder));
            foreach (var id in ids) AssetDatabase.ImportAsset(FbxPath(id), ImportAssetOptions.ForceSynchronousImport);
            foreach (var id in ids) Prepare(id);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        /// <summary>Liga o FBX a materiais URP externos (idempotente): Base + Normal da pasta textures/.</summary>
        static void Prepare(string id)
        {
            string fbx = FbxPath(id);
            var importer = AssetImporter.GetAtPath(fbx) as ModelImporter;
            if (importer == null) throw new FileNotFoundException("FBX não importado: " + fbx);

            var embedded = new List<Material>();
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(fbx)) if (o is Material m) embedded.Add(m);
            var map = importer.GetExternalObjectMap();
            bool changed = false;
            foreach (var m in embedded)
            {
                var key = new AssetImporter.SourceAssetIdentifier(typeof(Material), m.name);
                if (map.ContainsKey(key) && map[key] != null) continue;
                importer.AddRemap(key, CreateMaterial(id, m.name));
                changed = true;
            }
            if (changed) importer.SaveAndReimport();
        }

        static Material CreateMaterial(string id, string materialName)
        {
            string matDir = Dir + "/" + id + "/Materials";
            if (!AssetDatabase.IsValidFolder(matDir)) AssetDatabase.CreateFolder(Dir + "/" + id, "Materials");
            string path = matDir + "/M_" + materialName + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            string tag = PickTag(id, materialName);
            string texDir = Dir + "/" + id + "/textures/";
            var diff = FindTexture(texDir, id + tag + "_diff_1k");
            var nor = FindTexture(texDir, id + tag + "_nor_gl_1k");
            mat.SetTexture("_BaseMap", diff);
            mat.SetColor("_BaseColor", Color.white);
            SetCutout(mat, diff);
            mat.SetFloat("_Smoothness", 0.3f);
            mat.SetFloat("_Metallic", 0f);
            if (nor != null)
            {
                var imp = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(nor));
                if (imp.textureType != TextureImporterType.NormalMap)
                {
                    imp.textureType = TextureImporterType.NormalMap;
                    imp.SaveAndReimport();
                }
                mat.SetTexture("_BumpMap", nor);
                mat.EnableKeyword("_NORMALMAP");
            }
            // Vidro (ex.: do relógio): transparente
            if (materialName.ToLower().Contains("glass"))
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_ZWrite", 0f);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = 3000;
                mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.12f));
                mat.SetTexture("_BaseMap", null);
                mat.SetFloat("_Smoothness", 0.9f);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Folhas e grades: se a textura Base tem canal alfa, vira recorte (alpha clip) com as duas faces.</summary>
        static void SetCutout(Material mat, Texture2D diff)
        {
            bool cutout = false;
            if (diff != null)
            {
                var imp = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(diff)) as TextureImporter;
                if (imp != null && imp.DoesSourceTextureHaveAlpha())
                {
                    cutout = true;
                    if (!imp.alphaIsTransparency)
                    {
                        imp.alphaSource = TextureImporterAlphaSource.FromInput;
                        imp.alphaIsTransparency = true;
                        imp.SaveAndReimport();
                    }
                }
            }
            mat.SetFloat("_AlphaClip", cutout ? 1f : 0f);
            mat.SetFloat("_Cutoff", 0.5f);
            mat.SetFloat("_Cull", cutout ? 0f : 2f);
            if (cutout) mat.EnableKeyword("_ALPHATEST_ON"); else mat.DisableKeyword("_ALPHATEST_ON");
            mat.renderQueue = cutout ? (int)UnityEngine.Rendering.RenderQueue.AlphaTest : -1;
        }

        /// <summary>Escolhe o conjunto de texturas pelo nome do material: "_artwork", "_cover", "_paper" ou nenhum.</summary>
        static string PickTag(string id, string materialName)
        {
            string lower = materialName.ToLower();
            string best = "";
            foreach (var file in Directory.GetFiles(Dir + "/" + id + "/textures", "*_diff_1k.*"))
            {
                string n = Path.GetFileNameWithoutExtension(file); // id_tag_diff_1k
                string tag = n.Substring(id.Length, n.Length - id.Length - "_diff_1k".Length);
                if (tag.Length > 0 && lower.Contains(tag.Trim('_').ToLower()) && tag.Length > best.Length) best = tag;
            }
            return best;
        }

        static Texture2D FindTexture(string dir, string baseName)
        {
            foreach (var ext in new[] { ".jpg", ".png" })
            {
                var t = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + baseName + ext);
                if (t != null) return t;
            }
            return null;
        }
    }
}
