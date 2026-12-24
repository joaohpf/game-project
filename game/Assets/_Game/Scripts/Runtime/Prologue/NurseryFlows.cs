using System;

namespace Game.Prologue
{
    public enum CribStep { NotStarted, Assemble, Falling, ToWindow, WindowTalk, ToWall, WallTalk, Hang, MobileTalk, Done }
    public enum BoxStep { NotStarted, StoreMobile, Dismantle, CloseBox, Talk, Card }

    /// <summary>Nomes dos nós da segunda metade da cena 6 e da cena 7.</summary>
    public static class CribNodes
    {
        public const string Manual = "Cap00_Cena06_Manual";
        public const string Fall = "Cap00_Cena06_Grade";
        public const string Window = "Cap00_Cena06_Janela";
        public const string Wall = "Cap00_Cena06_Parede";
        public const string Mobile = "Cap00_Cena06_Mobile";
        public const string Boxes = "Cap00_Cena07_Caixas";
    }

    /// <summary>Montar o berço, levar para a janela, mudar de parede e pendurar o móbile, em C# puro.</summary>
    public sealed class CribFlow
    {
        // SUPOSIÇÃO: cinco peças, montadas nesta ordem, para caber em 1 a 2 minutos
        public const int Parts = 5;      // cabeceira, pé, grade de trás, colchão, grade da frente
        public const int Mattress = 3;   // só encaixa, sem parafuso
        public const string AssembleMission = "montar o berço";
        public const string WindowMission = "colocar o berço perto da janela";
        public const string WallMission = "mudar o berço de parede";
        public const string MobileMission = "pendurar o móbile";
        public const string AssembleHint = "[E] Pegar a peça  [Mouse] Encaixar  [Segurar clique e girar] Parafusar";
        public const string PushHint = "[E, segurar] Agarrar  [W A S D] Empurrar";

        readonly Action<string> _say;
        bool _manualRead;

        public CribFlow(Action<string> say) => _say = say;

        public CribStep Step { get; private set; } = CribStep.NotStarted;
        public int Part { get; private set; }     // peça da vez
        public bool Holding { get; private set; } // na mão (segue o mouse)
        public bool Snapped { get; private set; } // no lugar, falta o parafuso
        public bool Fell { get; private set; }    // a grade já caiu (uma vez só)
        public event Action<CribStep> StepChanged;
        public event Action<int> PartPlaced;      // peça encaixada (e parafusada)
        public event Action RailFell;

        public string Mission =>
            Step == CribStep.Assemble || Step == CribStep.Falling ? AssembleMission :
            Step == CribStep.ToWindow || Step == CribStep.WindowTalk ? WindowMission :
            Step == CribStep.ToWall || Step == CribStep.WallTalk ? WallMission :
            Step == CribStep.Hang ? MobileMission : "";

        public string Hint => Step == CribStep.Assemble ? AssembleHint : Step == CribStep.ToWindow || Step == CribStep.ToWall ? PushHint : "";

        void Go(CribStep step, string node = null)
        {
            Step = step;
            StepChanged?.Invoke(step);
            if (node != null) _say(node);
        }

        public void Begin()
        {
            Part = 0;
            Holding = Snapped = Fell = _manualRead = false;
            Go(CribStep.Assemble);
        }

        /// <summary>A câmera chegou nas peças pela primeira vez.</summary>
        public void Framed()
        {
            if (Step != CribStep.Assemble || _manualRead) return;
            _manualRead = true;
            _say(CribNodes.Manual);
        }

        public bool Pick()
        {
            if (Step != CribStep.Assemble || Holding || Snapped) return false;
            return Holding = true;
        }

        public void Snap()
        {
            if (!Holding) return;
            Holding = false;
            if (Part == Mattress) Place();
            else Snapped = true;
        }

        public void Screwed()
        {
            if (!Snapped) return;
            Snapped = false;
            Place();
        }

        void Place()
        {
            if (Part == Parts - 1 && !Fell)
            {
                Fell = true;
                RailFell?.Invoke();
                Go(CribStep.Falling, CribNodes.Fall);
                return;
            }
            PartPlaced?.Invoke(Part);
            if (++Part == Parts) Go(CribStep.ToWindow);
        }

        /// <summary>O berço chegou na área da vez.</summary>
        public void Arrived()
        {
            if (Step == CribStep.ToWindow) Go(CribStep.WindowTalk, CribNodes.Window);
            else if (Step == CribStep.ToWall) Go(CribStep.WallTalk, CribNodes.Wall);
        }

        public bool Hang()
        {
            if (Step != CribStep.Hang) return false;
            Go(CribStep.MobileTalk, CribNodes.Mobile);
            return true;
        }

        public void NodeCompleted(string node)
        {
            switch (Step)
            {
                case CribStep.Falling when node == CribNodes.Fall: Go(CribStep.Assemble); break;
                case CribStep.WindowTalk when node == CribNodes.Window: Go(CribStep.ToWall); break;
                case CribStep.WallTalk when node == CribNodes.Wall: Go(CribStep.Hang); break;
                case CribStep.MobileTalk when node == CribNodes.Mobile: Go(CribStep.Done); break;
            }
        }
    }

    /// <summary>Cena 7: três ações com E, as falas durante a última e a cartela.</summary>
    public sealed class BoxFlow
    {
        readonly Action<string> _say;

        public BoxFlow(Action<string> say) => _say = say;

        public BoxStep Step { get; private set; } = BoxStep.NotStarted;
        public bool Talked { get; private set; } // as falas acabaram: falta a fita chegar ao fim

        public string Prompt =>
            Step == BoxStep.StoreMobile ? "[E] Guardar o móbile" :
            Step == BoxStep.Dismantle ? "[E] Desmontar o berço" :
            Step == BoxStep.CloseBox ? "[E] Fechar a caixa" : "";

        public void Begin()
        {
            Talked = false;
            Step = BoxStep.StoreMobile;
        }

        public bool Interact()
        {
            if (Step != BoxStep.StoreMobile && Step != BoxStep.Dismantle && Step != BoxStep.CloseBox) return false;
            Step++;
            if (Step == BoxStep.Talk) _say(CribNodes.Boxes);
            return true;
        }

        public void NodeCompleted(string node)
        {
            if (Step == BoxStep.Talk && node == CribNodes.Boxes) Talked = true;
        }

        public void TapeDone()
        {
            if (Step == BoxStep.Talk && Talked) Step = BoxStep.Card;
        }
    }
}
