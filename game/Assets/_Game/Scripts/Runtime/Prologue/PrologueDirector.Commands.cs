using System;
using Game.Characters;
using UnityEngine;
using Yarn.Unity;

namespace Game.Prologue
{
    /// <summary>
    /// Comandos Yarn do prólogo. Cada um é uma ação na cena; o Yarn espera o comando terminar antes da próxima fala.
    /// Nomes (iguais aos de Cap00_Prologo.yarn): abrir_geladeira, pegar_cerveja, fechar_geladeira, largar_cerveja, fechar_exame,
    /// tranco_pulso, fechar_foto, bruna_aparece, abracar, bruna_volta.
    /// </summary>
    public partial class PrologueDirector
    {
        public const float BrunaDistance = 0.85f;     // Bruna ao lado do Daniel ao conversar
        public const float HugDistance = 0.45f;       // abraço: os sprites encostam
        public static readonly Vector3 BrunaInsideDoor = new Vector3(1.0f, 0.03f, 0f);

        static readonly string[] CommandNames =
        {
            "abrir_geladeira", "pegar_cerveja", "fechar_geladeira", "largar_cerveja", "fechar_exame",
            "tranco_pulso", "fechar_foto", "bruna_aparece", "abracar", "bruna_volta"
        };

        /// <summary>O registro de comandos do Yarn é estático: sem remover, recarregar a cena falha e os comandos ficam no diretor destruído.</summary>
        void UnregisterCommands()
        {
            foreach (var name in CommandNames) runner.RemoveCommandHandler(name);
        }

        // Os handlers são lambdas de propósito: o Yarn trata método de instância "puro" como comando com alvo (<<cmd NomeDoObjeto>>)
        void RegisterCommands()
        {
            runner.AddCommandHandler("abrir_geladeira", (Func<YarnTask>)(() => OpenFridge()));
            runner.AddCommandHandler("pegar_cerveja", (Action)(() => TakeBeer()));
            runner.AddCommandHandler("fechar_geladeira", (Func<YarnTask>)(() => CloseFridge()));
            runner.AddCommandHandler("largar_cerveja", (Action)(() => DropBeer())); // ainda sem uso no .yarn (cena de subir com a Bruna)
            runner.AddCommandHandler("fechar_exame", (Action)(() => examine.Close()));
            runner.AddCommandHandler("tranco_pulso", (Func<YarnTask>)(() => WristJolt()));
            runner.AddCommandHandler("fechar_foto", (Action)(() => examine.Close()));
            runner.AddCommandHandler("bruna_aparece", (Func<YarnTask>)(() => BrunaEnters()));
            runner.AddCommandHandler("abracar", (Func<YarnTask>)(() => Hug()));
            runner.AddCommandHandler("bruna_volta", (Func<YarnTask>)(() => BrunaLeaves()));
        }

        /// <summary>Espera da cena: false se o diretor foi destruído no meio (cena descarregada), sem deixar o cancelamento virar erro.</summary>
        async YarnTask<bool> WaitInScene(Func<bool> done)
        {
            try
            {
                await YarnTask.WaitUntil(done, destroyCancellationToken);
                return true;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
        }

        async YarnTask OpenFridge()
        {
            fridgeDoor.SetOpen(true);
            await WaitInScene(() => !fridgeDoor.IsMoving);
        }

        void TakeBeer()
        {
            // SUPOSIÇÃO: o sprite do Daniel não muda com a cerveja na mão; só a garrafa some da geladeira e a flag local hasBeer liga
            if (beerInFridge != null) beerInFridge.SetActive(false);
            _flow.NotifyBeerTaken();
        }

        /// <summary>Cerveja na mão esquerda do Daniel (a partir do fechar_geladeira, depois da fala dos vinagretes).</summary>
        public void HoldBeer() { if (heldBeer != null) heldBeer.Show(); }

        /// <summary>Esconde a cerveja da mão (comando largar_cerveja).</summary>
        public void DropBeer() { if (heldBeer != null) heldBeer.Hide(); }

        /// <summary>O jogador apertou E perto da geladeira aberta: a garrafa sai da prateleira, vai para a mão esquerda e a porta fecha.</summary>
        public void PickBeer()
        {
            if (beerInFridge != null) beerInFridge.SetActive(false);
            fridgeDoor.SetOpen(false);
            HoldBeer();
        }

        async YarnTask CloseFridge()
        {
            fridgeDoor.SetOpen(false);
            HoldBeer();
            await WaitInScene(() => !fridgeDoor.IsMoving);
        }

        async YarnTask WristJolt()
        {
            examine.Jolt();
            await WaitInScene(() => !examine.IsJolting);
        }

        /// <summary>Ponto ao lado do Daniel, na direção da porta leste (de onde a Bruna vem).</summary>
        Vector3 SpotBesideDaniel(float distance)
        {
            var from = daniel.transform.position;
            var dir = eastDoorEntry.position - from;
            dir.y = 0f;
            dir = dir.sqrMagnitude < 1e-4f ? Vector3.right : dir.normalized;
            var p = from + dir * distance;
            p.y = brunaYardSpot.position.y;
            return p;
        }

        void FaceEachOther()
        {
            bruna.SetPose(SpriteWalker.PoseToward(bruna.transform.position, daniel.transform.position));
            daniel.FacePose(SpriteWalker.PoseToward(daniel.transform.position, bruna.transform.position));
        }

        // Bruna vem do quintal: reaparece na porta leste e anda até o Daniel (com a folha de andar)
        async YarnTask BrunaEnters()
        {
            bruna.Teleport(eastDoorEntry.position);
            bruna.WalkTo(BrunaInsideDoor, SpotBesideDaniel(BrunaDistance));
            if (!await WaitInScene(() => !bruna.IsWalking)) return;
            FaceEachOther();
        }

        // Abraço simples: os sprites se aproximam
        async YarnTask Hug()
        {
            bruna.WalkTo(SpotBesideDaniel(HugDistance));
            if (!await WaitInScene(() => !bruna.IsWalking)) return;
            FaceEachOther();
        }

        // Bruna volta ao quintal pela porta; o diálogo continua assim que ela passa da porta
        async YarnTask BrunaLeaves()
        {
            bruna.WalkTo(BrunaInsideDoor, eastDoorEntry.position, brunaYardSpot.position);
            await WaitInScene(() => bruna.transform.position.x >= eastDoorEntry.position.x - 0.2f);
        }
    }
}
