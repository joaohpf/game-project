using System;
using Game.Characters;
using Game.Effects;
using Game.UI;
using UnityEngine;
using Yarn.Unity;

namespace Game.Prologue
{
    /// <summary>Comandos Yarn das cenas 5 em diante, a encenação do anúncio e o começo direto numa cena (menu do Editor).</summary>
    public partial class ChapterDirector
    {
        public const string StartSceneKey = "Game.Prologo.ComecarNaCena"; // SessionState: sobrevive à entrada no Play
        public const float BesideBruna = 0.65f;
        const float FireLightBoost = 2.6f;

        [SerializeField] SpriteWalker[] huggers;    // Paty, Gustavo, Léo
        [SerializeField] Vector3[] hugPaty, hugGustavo, hugLeo;
        [SerializeField] GameObject grillFire;
        [SerializeField] LightFlicker emberLight;
        [SerializeField] Vector3 announceSpot;      // onde o Daniel fica ao lado da Bruna
        [SerializeField] Vector3 bedroomDanielStart, yardDanielStart;

        static readonly string[] CommandNames = { "abraco_coletivo", "linguica_pega_fogo", "escurecer", "clarear" };

        public Vector3 AnnounceSpot => announceSpot;
        public Vector3[][] HugRoutes => new[] { hugPaty, hugGustavo, hugLeo };
        public bool GrillOnFire => grillFire.activeSelf;

        void Awake()
        {
            // lambdas de propósito: ver PrologueDirector.RegisterCommands
            runner.AddCommandHandler("abraco_coletivo", (Func<YarnTask>)(() => GroupHug()));
            runner.AddCommandHandler("linguica_pega_fogo", (Action)(() => SetGrillOnFire()));
            runner.AddCommandHandler("escurecer", (Func<YarnTask>)(() => Fade(1f)));
            runner.AddCommandHandler("clarear", (Func<YarnTask>)(() => Fade(0f)));
        }

        void OnDestroy()
        {
            if (runner == null) return;
            foreach (var name in CommandNames) runner.RemoveCommandHandler(name);
        }

        async YarnTask Fade(float alpha)
        {
            fade.FadeTo(alpha);
            await SceneWait.Until(this, () => !fade.IsFading);
        }

        async YarnTask GroupHug()
        {
            var routes = HugRoutes;
            for (int i = 0; i < huggers.Length; i++)
            {
                var body = huggers[i].GetComponent<Collider>();
                if (body != null) body.enabled = false;
                huggers[i].WalkTo(routes[i]);
            }
            if (!await SceneWait.Until(this, () => !Array.Exists(huggers, h => h.IsWalking))) return;
            var couple = (bruna.transform.position + daniel.transform.position) / 2f;
            foreach (var h in huggers) h.SetPose(SpriteWalker.PoseToward(h.transform.position, couple));
        }

        public void SetGrillOnFire()
        {
            grillFire.SetActive(true);
            emberLight.BaseIntensity *= FireLightBoost; // a mesma luz da brasa, mais forte: nenhuma sombra nova
        }

        /// <summary>O Daniel dá os passos até ao lado da Bruna e os dois se olham.</summary>
        void StandBesideBruna()
        {
            daniel.StepTo(announceSpot);
            _facePending = true;
        }

        void FaceBruna()
        {
            _facePending = false;
            var at = daniel.transform.position;
            daniel.FacePose(SpriteWalker.PoseToward(at, bruna.transform.position));
            bruna.SetPose(SpriteWalker.PoseToward(bruna.transform.position, at));
        }

        /// <summary>Cena pedida pelo menu (ou pelo teste): lê e apaga. 0 = começo normal.</summary>
        public static int TakeStartScene()
        {
#if UNITY_EDITOR
            int scene = UnityEditor.SessionState.GetInt(StartSceneKey, 0);
            UnityEditor.SessionState.EraseInt(StartSceneKey);
            return scene;
#else
            return 0;
#endif
        }

        /// <summary>Monta a casa como estaria no começo da cena 3, 4 ou 5.</summary>
        public void StartAt(int scene)
        {
            director.SkipToDone();
            if (scene == 6 || scene == 7 || scene == 66)
            {
                fade.FadeTo(1f);
                fade.Step(ScreenFade.Seconds);
                if (bedroomDoor.IsOpen) bedroomDoor.Toggle();
                _paintScene = scene;
                Flow.Jump(6);
                return;
            }
            if (scene == 3)
            {
                Place(yardDanielStart);
                director.HoldBeer();
            }
            else
            {
                Place(bedroomDanielStart);
                bruna.Teleport(upRoute[upRoute.Length - 1]); // nas duas, ela começa lá em cima
                testBox.SetActive(scene == 4);
                if (!bedroomDoor.IsOpen) bedroomDoor.Toggle();
            }
            Flow.Jump(scene);
        }

        void Place(Vector3 position)
        {
            var body = daniel.GetComponent<CharacterController>();
            body.enabled = false;
            daniel.transform.position = position;
            body.enabled = true;
        }
    }
}
