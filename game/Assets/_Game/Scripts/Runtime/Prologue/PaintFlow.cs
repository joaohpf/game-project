using System;

namespace Game.Prologue
{
    public enum PaintStep
    {
        NotStarted,
        Painting,    // paredes, uma por vez
        Smudge,      // a Bruna levanta com o pincel
        Throw,       // [Clique] jogar tinta
        ThrowTalk,
        Pull,        // [E] puxar para perto
        Kiss,
        Done         // três paredes pintadas. A etapa C (o berço) continua daqui
    }

    /// <summary>Nomes dos nós do Cap00_Cena06.yarn.</summary>
    public static class PaintNodes
    {
        public const string Wall1 = "Cap00_Cena06_Parede1";
        public const string Wall2 = "Cap00_Cena06_Parede2";
        public const string Wall3 = "Cap00_Cena06_Parede3";
        public const string Splash = "Cap00_Cena06_Tinta";
        public const string Kiss = "Cap00_Cena06_Beijo";
    }

    /// <summary>Cena 6 (pintura, tinta e beijo) em C# puro: o PaintDirector avisa o que aconteceu, o fluxo decide o passo.</summary>
    public sealed class PaintFlow
    {
        public const int Walls = 3;
        // SUPOSIÇÃO: os momentos das falas (o roteiro não diz quando) e a parede só fechar depois de a conversa dela começar
        public const float TalkAt = 0.15f;    // cobertura em que a conversa da parede começa
        public const float SmudgeAt = 0.75f;  // parede 3: a Bruna interrompe
        public const string Mission = "pintar o quarto";
        public const string PaintHint = "[Clique no balde] Molhar o rolo  [Mouse, arrastar] Pintar";

        readonly Action<string> _startNode;
        readonly bool[] _talked = new bool[2];

        public PaintFlow(Action<string> startNode) => _startNode = startNode;

        public PaintStep Step { get; private set; } = PaintStep.NotStarted;
        public int Painted { get; private set; } // paredes prontas (0 a 3); também é a parede da vez
        public event Action<PaintStep> StepChanged;
        public event Action<int> WallCompleted;

        void Go(PaintStep step, string node = null)
        {
            Step = step;
            StepChanged?.Invoke(step);
            if (node != null) _startNode(node);
        }

        public void Begin()
        {
            Painted = 0;
            _talked[0] = _talked[1] = false;
            Go(PaintStep.Painting);
        }

        void Complete()
        {
            int wall = Painted++;
            WallCompleted?.Invoke(wall);
        }

        /// <summary>Cobertura da parede da vez; 'talking' = há fala rolando (a próxima conversa espera).</summary>
        public void Coverage(float coverage, bool talking)
        {
            if (Step != PaintStep.Painting) return;
            if (Painted < 2)
            {
                if (coverage >= TalkAt && !_talked[Painted] && !talking)
                {
                    _talked[Painted] = true;
                    _startNode(Painted == 0 ? PaintNodes.Wall1 : PaintNodes.Wall2);
                }
                // a parede só fecha com a conversa dela começada: nenhuma fala do roteiro se perde
                if (coverage >= Props.PaintWall.CompleteAt && _talked[Painted]) Complete();
            }
            else if (coverage >= SmudgeAt && !talking) Go(PaintStep.Smudge, PaintNodes.Wall3);
        }

        public bool Click()
        {
            if (Step != PaintStep.Throw) return false;
            Go(PaintStep.ThrowTalk, PaintNodes.Splash);
            return true;
        }

        public bool Interact()
        {
            if (Step != PaintStep.Pull) return false;
            Go(PaintStep.Kiss);
            return true;
        }

        /// <summary>Os dois já estão juntos: as falas do beijo.</summary>
        public void Together()
        {
            if (Step == PaintStep.Kiss) _startNode(PaintNodes.Kiss);
        }

        public void NodeCompleted(string node)
        {
            switch (Step)
            {
                case PaintStep.Smudge when node == PaintNodes.Wall3: Complete(); Go(PaintStep.Throw); break;
                case PaintStep.ThrowTalk when node == PaintNodes.Splash: Go(PaintStep.Pull); break;
                case PaintStep.Kiss when node == PaintNodes.Kiss: Go(PaintStep.Done); break;
            }
        }
    }
}
