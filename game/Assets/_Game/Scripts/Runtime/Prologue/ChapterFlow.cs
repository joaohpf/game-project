using System;

namespace Game.Prologue
{
    public enum ChapterStep
    {
        Waiting,        // depois das cenas 1 e 2: o Daniel leva a cerveja até o grupo
        YardTalk,       // cena 3
        FetchIce,       // missão: E na geladeira
        ReturnIce,      // com o saco na mão: E na caixa térmica
        IceTalk,        // "Na volta"
        GoUpstairs,     // a Bruna sobe; o E no criado-mudo vale quando ela já está lá
        TakeBox,        // gaveta aberta
        BoxView,        // caixinha em close
        BedroomTalk,    // cena 4
        GoDownstairs,   // os dois descem
        AnnounceTalk,   // cena 5
        HoldBox,        // [E, segurar]
        RevealTalk,     // revelação, abraço, linguiça, tela preta
        Finished        // tela preta; a cena 6 (PaintFlow) continua daqui
    }

    public enum ChapterTarget { None, Freezer, Cooler, Drawer }

    /// <summary>Nomes dos nós do Cap00_Cenas345.yarn.</summary>
    public static class ChapterNodes
    {
        public const string Yard = "Cap00_Cena03_Quintal";
        public const string Ice = "Cap00_Cena03_Volta";
        public const string Bedroom = "Cap00_Cena04_Quarto";
        public const string Announce = "Cap00_Cena05_Anuncio";
        public const string Reveal = "Cap00_Cena05_Revelacao";
    }

    /// <summary>
    /// Máquina de estados das cenas 3, 4 e 5, em C# puro (como o PrologueFlow, e encadeada depois do Done dele). O ChapterDirector
    /// avisa o que o jogador e a Bruna fizeram; o fluxo decide o passo e pede o nó do Yarn.
    /// </summary>
    public sealed class ChapterFlow
    {
        public const float HoldSeconds = 1.5f;   // SUPOSIÇÃO: tempo segurando o E
        public const float RewindSeconds = 0.6f; // soltou antes do fim: a barra volta
        public const string IceMission = "buscar o gelo";

        readonly Action<string> _startNode;
        bool _brunaArrived, _holdArmed;

        public ChapterFlow(Action<string> startNode) => _startNode = startNode;

        public ChapterStep Step { get; private set; } = ChapterStep.Waiting;
        public float Progress { get; private set; } // barra do "segurar E" (0 a 1)
        public event Action<ChapterStep> StepChanged;

        public bool BrunaArrived => _brunaArrived;

        public bool MovementLocked => Step == ChapterStep.BoxView || Step == ChapterStep.BedroomTalk || Step == ChapterStep.AnnounceTalk
            || Step == ChapterStep.HoldBox || Step == ChapterStep.RevealTalk || Step == ChapterStep.Finished;

        public string Mission => Step == ChapterStep.FetchIce || Step == ChapterStep.ReturnIce ? IceMission : "";

        public string Hint
        {
            get
            {
                if (Step == ChapterStep.FetchIce || Step == ChapterStep.ReturnIce) return "[Shift] Correr  [E] Pegar";
                return Step == ChapterStep.BoxView ? "[Mouse] Girar   [E] Fechar" : "";
            }
        }

        public string PromptFor(ChapterTarget near)
        {
            if (Step == ChapterStep.HoldBox) return "[E, segurar] Mostrar a caixinha junto com Bruna";
            if (Step == ChapterStep.FetchIce && near == ChapterTarget.Freezer) return "[E] Pegar o gelo";     // SUPOSIÇÃO: texto do aviso
            if (Step == ChapterStep.ReturnIce && near == ChapterTarget.Cooler) return "[E] Colocar o gelo";   // SUPOSIÇÃO: texto do aviso
            if (Step == ChapterStep.GoUpstairs && _brunaArrived && near == ChapterTarget.Drawer) return "[E] Abrir a gaveta";
            if (Step == ChapterStep.TakeBox && near == ChapterTarget.Drawer) return "[E] Pegar a caixinha com o teste";
            return "";
        }

        void Go(ChapterStep step, string node = null)
        {
            Step = step;
            Progress = 0f;
            _holdArmed = false;
            StepChanged?.Invoke(step);
            if (node != null) _startNode(node);
        }

        /// <summary>Começa direto numa cena (menu de teste): 3 a 6.</summary>
        public void Jump(int scene)
        {
            _brunaArrived = false;
            if (scene == 4) Go(ChapterStep.GoUpstairs);
            else if (scene == 5) Go(ChapterStep.GoDownstairs);
            else if (scene == 6) Go(ChapterStep.Finished);
            else Go(ChapterStep.Waiting);
        }

        public void NotifyBrunaArrived() => _brunaArrived = true;

        /// <summary>O Daniel está junto do grupo no quintal. Na cena 5 só abre com a Bruna já lá; antes disso, nada trava.</summary>
        public void NotifyNearGroup()
        {
            if (Step == ChapterStep.Waiting) Go(ChapterStep.YardTalk, ChapterNodes.Yard);
            else if (Step == ChapterStep.GoDownstairs && _brunaArrived) Go(ChapterStep.AnnounceTalk, ChapterNodes.Announce);
        }

        /// <summary>E do jogador; false = não havia o que fazer.</summary>
        public bool Interact(ChapterTarget near)
        {
            switch (Step)
            {
                case ChapterStep.FetchIce when near == ChapterTarget.Freezer: Go(ChapterStep.ReturnIce); return true;
                case ChapterStep.ReturnIce when near == ChapterTarget.Cooler: Go(ChapterStep.IceTalk, ChapterNodes.Ice); return true;
                case ChapterStep.GoUpstairs when near == ChapterTarget.Drawer && _brunaArrived: Go(ChapterStep.TakeBox); return true;
                case ChapterStep.TakeBox when near == ChapterTarget.Drawer: Go(ChapterStep.BoxView); return true;
                case ChapterStep.BoxView: Go(ChapterStep.BedroomTalk, ChapterNodes.Bedroom); return true;
                default: return false;
            }
        }

        /// <summary>Um quadro do "segurar E". Só conta um aperto novo (o E que passou a última fala não serve).</summary>
        public void Hold(bool held, float dt)
        {
            if (Step != ChapterStep.HoldBox) return;
            if (!held) _holdArmed = true;
            Progress = held && _holdArmed ? Progress + dt / HoldSeconds : Math.Max(0f, Progress - dt / RewindSeconds);
            if (Progress >= 1f) Go(ChapterStep.RevealTalk, ChapterNodes.Reveal);
        }

        public void NodeCompleted(string node)
        {
            switch (Step)
            {
                case ChapterStep.YardTalk when node == ChapterNodes.Yard: Go(ChapterStep.FetchIce); break;
                case ChapterStep.IceTalk when node == ChapterNodes.Ice: _brunaArrived = false; Go(ChapterStep.GoUpstairs); break;
                case ChapterStep.BedroomTalk when node == ChapterNodes.Bedroom: _brunaArrived = false; Go(ChapterStep.GoDownstairs); break;
                case ChapterStep.AnnounceTalk when node == ChapterNodes.Announce: Go(ChapterStep.HoldBox); break;
                case ChapterStep.RevealTalk when node == ChapterNodes.Reveal: Go(ChapterStep.Finished); break;
            }
        }
    }
}
