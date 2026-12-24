using System.Linq;
using Game.Characters;
using Game.Effects;
using Game.Examine;
using Game.Prologue;
using Game.Props;
using Game.UI;
using UnityEditor;
using UnityEngine;
using Yarn.Unity;

namespace Game.Editor
{
    /// <summary>
    /// Cenas 3, 4 e 5 na Loc01: rotas, gaveta com a caixinha, saco de gelo, fogo na grelha, tela preta e o ChapterDirector.
    /// As rotas foram medidas contra os colisores da casa (o teste das rotas confere).
    /// </summary>
    public static class Loc01ChapterBuilder
    {
        public const string FireName = "FogoLinguica", IceInCoolerName = "SacoDeGeloNaCaixa", HeldIceName = "GeloNaMao";
        public const string IceSheetPath = "Assets/_Game/Art/Characters/SPR_Gelo_Mao.png";
        const string FlameMaterialPath = "Assets/_Game/Art/Environments/Loc01/M_Quintal_Fogo.mat";
        const float Y0 = Loc01Util.UpperFloorY + 0.03f, G = 0.03f;

        public static readonly Vector3 CoolerSpot = new Vector3(12.6f, G, -1.4f);
        public static readonly Vector3 DrawerSpot = new Vector3(Loc01BedroomBuilder.BedX + 1.1f, Y0, 2.3f);
        public static readonly Vector3 AnnounceSpot = new Vector3(10.66f, G, 2.66f);
        public static readonly Vector3 YardDanielStart = new Vector3(3.4f, G, 0f);
        public static readonly Vector3 BedroomDanielStart = new Vector3(-2.65f, Y0, 1.0f);

        /// <summary>Do lugar da Bruna no quintal até ao lado do criado-mudo, pela porta leste, a sala, a escada e o corredor.</summary>
        public static Vector3[] UpRoute(Vector3 yard)
        {
            float x = Loc01StairBuilder.CenterX;
            return new[]
            {
                yard, new Vector3(-1.8f, G, -0.56f), new Vector3(-2.76f, G, -1.52f), new Vector3(-3.96f, G, -2.24f), new Vector3(x, G, -2.9f),
                new Vector3(x, G, Loc01StairBuilder.StartZ), new Vector3(x, Y0, Loc01StairBuilder.EndZ), new Vector3(x, Y0, 1.65f),
                new Vector3(-6.48f, Y0, 1.65f), new Vector3(-5.88f, Y0, 0.57f), new Vector3(-5.88f, Y0, 0.33f), new Vector3(-5.64f, Y0, 0.09f),
                new Vector3(-2.52f, Y0, 0.09f), new Vector3(-2.28f, Y0, 0.33f), new Vector3(-2.2f, Y0, 1.7f)
            };
        }

        // abraço: Paty e Gustavo um de cada lado do casal; o Léo vem da ponta da mesa, por trás das cadeiras
        static readonly Vector3[] HugPaty = { new Vector3(9.72f, G, 1.72f) };
        static readonly Vector3[] HugGustavo = { new Vector3(11.14f, G, 3.14f) };
        static readonly Vector3[] HugLeo =
        {
            new Vector3(5.83f, G, 1.06f), new Vector3(6.07f, G, 1.3f), new Vector3(7.63f, G, 1.42f), new Vector3(8.71f, G, 1.42f), new Vector3(9.19f, G, 1.19f)
        };

        public static ChapterDirector Build(Transform root, Transform moveis, Camera cam, GameObject daniel, GameObject bruna)
        {
            var director = root.GetComponentInChildren<PrologueDirector>(true);
            var go = new GameObject("DiretorCenas");
            go.transform.SetParent(root, false);
            var chapter = go.AddComponent<ChapterDirector>();

            var drawer = BuildDrawer(root, out var box);
            var door = Named(root, Loc01DoorBuilder.BedroomDoorName).GetComponent<DoorInteraction>();
            var so = new SerializedObject(chapter);
            void Ref(string field, Object value) => so.FindProperty(field).objectReferenceValue = value;
            Ref("director", director);
            Ref("runner", root.Find(Loc01PrologueBuilder.DialogueName).GetComponent<DialogueRunner>());
            Ref("hud", root.GetComponentInChildren<HudTextView>(true));
            Ref("daniel", daniel.GetComponent<DanielController>());
            Ref("bruna", bruna.GetComponent<SpriteWalker>());
            Ref("examine", root.GetComponentInChildren<ExamineView>(true) ?? cam.GetComponentInChildren<ExamineView>(true));
            Ref("fade", Loc01PrologueUiBuilder.BuildFade(root));
            Ref("freezerSpot", Spot(root, "PontoCongelador", Loc01Plan.FridgeTarget)); // SUPOSIÇÃO: o gelo fica no congelador da geladeira
            Ref("coolerSpot", Spot(root, "PontoCaixaTermica", CoolerSpot));
            Ref("drawerSpot", Spot(root, "PontoGaveta", DrawerSpot));
            Ref("bedroomDoor", door);
            Ref("drawer", drawer);
            Ref("testBox", box);
            Ref("heldIce", Loc01HeldBeerBuilder.Build(daniel, HeldIceName, "Gelo", IceSheetPath, "M_Gelo_Mao", new Vector2(16f, 18f), new Vector2(8f, 3f)));
            Ref("iceInCooler", BuildIceBag(root));
            BuildFire(root, out var fire, out var ember);
            Ref("grillFire", fire);
            Ref("emberLight", ember);
            so.FindProperty("announceSpot").vector3Value = AnnounceSpot;
            so.FindProperty("yardDanielStart").vector3Value = YardDanielStart;
            so.FindProperty("bedroomDanielStart").vector3Value = BedroomDanielStart;
            SetPoints(so.FindProperty("upRoute"), UpRoute(bruna.transform.position));
            SetPoints(so.FindProperty("hugPaty"), HugPaty);
            SetPoints(so.FindProperty("hugGustavo"), HugGustavo);
            SetPoints(so.FindProperty("hugLeo"), HugLeo);
            var huggers = so.FindProperty("huggers");
            var names = new[] { Loc01GuestsBuilder.PatyName, Loc01GustavoBuilder.GustavoName, Loc01GuestsBuilder.LeoName };
            huggers.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++) huggers.GetArrayElementAtIndex(i).objectReferenceValue = Named(root, names[i]).GetComponent<SpriteWalker>();
            so.ApplyModifiedPropertiesWithoutUndo();

            var wiring = new SerializedObject(director);
            wiring.FindProperty("chapter").objectReferenceValue = chapter;
            wiring.ApplyModifiedPropertiesWithoutUndo();

            var paint = Loc01PaintBuilder.Build(root, go, cam, daniel, bruna);
            Loc01CribStageBuilder.Build(root, go, paint, daniel, bruna);
            var link = new SerializedObject(chapter);
            link.FindProperty("paint").objectReferenceValue = paint;
            link.ApplyModifiedPropertiesWithoutUndo();
            return chapter;
        }

        static Transform Named(Transform root, string name) => root.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        static Transform Spot(Transform root, string name, Vector3 at)
        {
            var t = new GameObject(name).transform;
            t.SetParent(root, false);
            t.position = at;
            return t;
        }

        static void SetPoints(SerializedProperty prop, Vector3[] points)
        {
            prop.arraySize = points.Length;
            for (int i = 0; i < points.Length; i++) prop.GetArrayElementAtIndex(i).vector3Value = points[i];
        }

        /// <summary>A gaveta do criado-mudo do lado leste (peça separada do modelo) desliza para a frente, com a caixinha dentro.</summary>
        static SlidingDrawer BuildDrawer(Transform root, out GameObject box)
        {
            var front = root.GetComponentsInChildren<Transform>(true).Where(t => t.name == Loc01BedroomBuilder.NightstandName)
                .OrderByDescending(t => t.position.x).First();
            var part = front.GetComponentsInChildren<MeshFilter>(true).First(f => f.sharedMesh.name.Contains("drawer")).transform;
            var bounds = part.GetComponent<Renderer>().bounds;
            var drawer = part.gameObject.AddComponent<SlidingDrawer>();
            var so = new SerializedObject(drawer);
            so.FindProperty("openOffset").vector3Value = new Vector3(0f, 0f, -0.24f);
            so.ApplyModifiedPropertiesWithoutUndo();
            box = Loc01TestBoxBuilder.Build(part, new Vector3(bounds.center.x, bounds.min.y + 0.025f, bounds.min.z + 0.1f)).gameObject;
            return drawer;
        }

        /// <summary>O saco de gelo por cima das pedras da caixa térmica; escondido até o Daniel colocar.</summary>
        static GameObject BuildIceBag(Transform root)
        {
            var bag = new GameObject(IceInCoolerName).transform;
            bag.SetParent(root, false);
            bag.position = new Vector3(CoolerSpot.x, 0.44f, CoolerSpot.z);
            bag.rotation = Quaternion.Euler(0f, -14f, 0f);
            var film = Loc01Materials.Plain("M_Quintal_SacoGelo", new Color(0.82f, 0.9f, 0.97f), 0.85f);
            var label = Loc01Materials.Plain("M_Quintal_SacoGeloRotulo", new Color(0.2f, 0.45f, 0.72f), 0.5f);
            Loc01Bevel.Apply(Loc01Util.Box("Saco", bag, Vector3.zero, new Vector3(0.34f, 0.11f, 0.22f), film, false, false), 0.045f);
            Loc01Util.Box("Rotulo", bag, new Vector3(0f, 0.057f, 0f), new Vector3(0.17f, 0.004f, 0.11f), label, false, false);
            bag.gameObject.SetActive(false);
            return bag.gameObject;
        }

        /// <summary>Chamas e fumaça escura sobre as linguiças, apagadas até a cena; a luz é a da brasa, que já existe.</summary>
        static void BuildFire(Transform root, out GameObject fire, out LightFlicker ember)
        {
            var light = Named(root, Loc01BarbecueBuilder.EmberLightName);
            ember = light.GetComponent<LightFlicker>();
            var grill = light.parent;
            var smoke = grill.Find("Fumaca").gameObject;
            var sausage = Named(grill, "Linguica3").position;
            fire = new GameObject(FireName);
            fire.transform.SetParent(root, false);
            fire.transform.position = sausage;

            var material = AssetDatabase.LoadAssetAtPath<Material>(FlameMaterialPath);
            if (material == null)
            {
                material = new Material(smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial);
                AssetDatabase.CreateAsset(material, FlameMaterialPath);
            }
            material.SetColor("_BaseColor", new Color(2.6f, 1.6f, 0.7f, 1f)); // acima de 1: o bloom acende as chamas
            EditorUtility.SetDirty(material);

            var dark = Object.Instantiate(smoke, fire.transform);
            dark.name = "FumacaDoFogo";
            dark.transform.position = sausage + Vector3.up * 0.25f;
            var darkMain = dark.GetComponent<ParticleSystem>().main;
            darkMain.startColor = new Color(0.22f, 0.2f, 0.19f, 1f);

            var flames = Object.Instantiate(smoke, fire.transform);
            flames.name = "Chamas";
            flames.transform.position = sausage + Vector3.up * 0.06f;
            var ps = flames.GetComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.6f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.45f, 0.9f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.16f, 0.34f);
            main.maxParticles = 60;
            var emission = ps.emission;
            emission.rateOverTime = 70f;
            var shape = ps.shape;
            shape.scale = new Vector3(0.6f, 0.25f, 0.05f);
            var size = ps.sizeOverLifetime;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));
            var noise = ps.noise;
            noise.strength = 0.2f;
            noise.frequency = 1.5f;
            var force = ps.forceOverLifetime;
            force.enabled = false;
            var color = ps.colorOverLifetime;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.92f, 0.45f), 0f), new GradientColorKey(new Color(1f, 0.45f, 0.08f), 0.45f), new GradientColorKey(new Color(0.75f, 0.1f, 0.02f), 1f) },
                new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) });
            color.color = grad;
            flames.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            fire.SetActive(false);
        }
    }
}
