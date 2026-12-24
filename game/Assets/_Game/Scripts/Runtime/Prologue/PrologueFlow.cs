using System;
using System.Collections.Generic;

namespace Game.Prologue
{
    public enum PrologueStep
    {
        NotStarted,
        KitchenIntro,     // fala do Gustavo e do Daniel (Daniel livre)
        WalkHint,         // dica [W A S D]
        FridgeHint,       // dica [E] da geladeira
        FridgeScene,      // porta abre, fala do vinagrete (a porta fica aberta)
        BeerPickHint,     // dica [E] pegar a cerveja (livre; o E só vale perto da geladeira); ao pegar, a porta fecha
        GoToLiving,       // anda até a sala
        ExploreLiving,    // dica [F]; Distintivo, Celular e Foto brilham
        ExamineScene,     // fala do Distintivo ou do Celular
        PhotoDescription, // objeto da foto em close + narração
        PhotoPickHint,    // dica [E] pegar a foto
        PhotoFront,       // foto na mão, dica [Mouse] Virar
        PhotoScene,       // verso, lua de mel, tranco do pulso, "Caralho, que dor!"
        BrunaScene,       // Bruna aparece, escolha, ramos, falas comuns, Bruna volta
        Done,             // objetivo na tela, Daniel livre; ainda dá para examinar Distintivo, Celular e Foto
        PhotoReview       // depois do Done: foto em close só para olhar e girar (sem cena); E/Esc fecha
    }

    public enum PrologueTarget { None, Fridge, Badge, Phone, Photo }

    /// <summary>Nomes dos nós do Cap00_Prologo.yarn que o fluxo dispara.</summary>
    public static class PrologueNodes
    {
        public const string Kitchen = "Cap00_Cena01_Cozinha";
        public const string Fridge = "Cap00_Cena01_Geladeira";
        public const string Badge = "Cap00_Cena02_Distintivo";
        public const string Phone = "Cap00_Cena02_Celular";
        public const string PhotoDescription = "Cap00_Cena02_FotoDescricao";
        public const string Photo = "Cap00_Cena02_Foto";
        public const string Bruna = "Cap00_Cena02_Bruna";
    }

    /// <summary>
    /// Máquina de estados do prólogo (cenas 1 e 2), em C# puro: quem manda o que acontece é o PrologueDirector, que avisa aqui
    /// o que o jogador fez (andou, E, F, virou a foto) e quando cada nó do Yarn terminou. O fluxo só decide o próximo passo
    /// e pede para iniciar um nó. Testável no EditMode.
    /// </summary>
    public sealed class PrologueFlow
    {
        public const string ObjectiveLine = "— Leve a cerveja pro quintal"; // SUPOSIÇÃO: texto do protótipo do João

        readonly Action<string> _startNode;
        PrologueStep _resume = PrologueStep.ExploreLiving;

        public PrologueFlow(Action<string> startNode) => _startNode = startNode;

        readonly HashSet<PrologueTarget> _examined = new HashSet<PrologueTarget>();

        public PrologueStep Step { get; private set; } = PrologueStep.NotStarted;
        public bool HasBeer { get; private set; }
        public event Action<PrologueStep> StepChanged;
        public bool NotesOpen { get; private set; } // close dos bilhetes da geladeira aberto (não é um passo: o passo continua o mesmo)
        public event Action<bool> NotesViewChanged;  // true = abrir o close dos bilhetes, false = fechar
        public string ZoomedNote { get; private set; } // bilhete aberto sozinho (nome do objeto); null = os três juntos
        public event Action<string> NoteZoomChanged;   // nome = abrir esse bilhete em zoom; null = voltar aos três
        public event Action BeerPicked; // o jogador pegou a cerveja: o diretor fecha a geladeira e põe a garrafa na mão

        public bool MovementLocked
        {
            get
            {
                if (NotesOpen) return true;
                switch (Step)
                {
                    case PrologueStep.WalkHint:
                    case PrologueStep.FridgeHint:
                    case PrologueStep.GoToLiving:
                    case PrologueStep.ExploreLiving:
                    case PrologueStep.Done:
                    case PrologueStep.NotStarted:
                    case PrologueStep.KitchenIntro: // falas com o Daniel livre: o diálogo avança com E/Enter, não trava o andar
                    case PrologueStep.FridgeScene:
                    case PrologueStep.BeerPickHint:
                    case PrologueStep.BrunaScene:
                        return false;
                    default:
                        return true;
                }
            }
        }

        public string HintText
        {
            get
            {
                if (NotesOpen) return ZoomedNote != null ? "[E] Voltar" : "Clique em um bilhete   [E] Fechar";
                switch (Step)
                {
                    case PrologueStep.WalkHint: return "[W A S D] Andar";
                    case PrologueStep.FridgeHint: return "[E] Abrir a geladeira";
                    case PrologueStep.BeerPickHint: return "[E] Pegar a cerveja";
                    case PrologueStep.PhotoReview: return "[Mouse] Girar   [E] Fechar";
                    case PrologueStep.ExploreLiving: return "[F] Examinar objetos com brilho";
                    case PrologueStep.PhotoPickHint: return "[E] Pegar a foto (com a mão direita)";
                    case PrologueStep.PhotoFront: return "[Mouse] Virar";
                    default: return "";
                }
            }
        }

        public string ObjectiveText => Step == PrologueStep.Done ? ObjectiveLine : "";

        /// <summary>Aviso de interação mostrado só quando o jogador está perto do objeto certo.</summary>
        public string PromptFor(PrologueTarget near)
        {
            if (NotesOpen) return "";
            if (Step == PrologueStep.FridgeHint && near == PrologueTarget.Fridge) return "[E] Abrir a geladeira";
            if (Step == PrologueStep.BeerPickHint && near == PrologueTarget.Fridge) return "[E] Pegar a cerveja";
            if ((Step == PrologueStep.ExploreLiving || Step == PrologueStep.Done) && IsOnTable(near)) return ExaminePrompts[near];
            return "";
        }

        static bool IsOnTable(PrologueTarget kind) => kind == PrologueTarget.Badge || kind == PrologueTarget.Phone || kind == PrologueTarget.Photo;

        // textos prontos por alvo: o aviso e o nome flutuante são pedidos a cada quadro
        static readonly Dictionary<PrologueTarget, string> ExaminePrompts = new Dictionary<PrologueTarget, string>
        {
            { PrologueTarget.Badge, "[F] Examinar distintivo" }, { PrologueTarget.Phone, "[F] Examinar celular" }, { PrologueTarget.Photo, "[F] Examinar foto" }
        };
        static readonly Dictionary<PrologueTarget, string> Labels = new Dictionary<PrologueTarget, string>
        {
            { PrologueTarget.Badge, "Distintivo" }, { PrologueTarget.Phone, "Celular" }, { PrologueTarget.Photo, "Foto" }
        };

        /// <summary>Nome mostrado em cima da setinha; vazio para quem não é da mesa.</summary>
        public static string LabelOf(PrologueTarget kind) => Labels.TryGetValue(kind, out var label) ? label : "";

        /// <summary>Objeto da mesa que o F examinaria agora (destaque e setinha); None se o aviso dele não vale neste momento.</summary>
        public PrologueTarget SelectedOnTable(PrologueTarget near) => IsOnTable(near) && PromptFor(near) != "" ? near : PrologueTarget.None;

        /// <summary>Passos em que o jogador anda livre, sem fala nem close: dá para examinar os bilhetes da geladeira (F).</summary>
        public static bool NotesAllowedIn(PrologueStep step)
        {
            switch (step)
            {
                case PrologueStep.WalkHint:
                case PrologueStep.FridgeHint:
                case PrologueStep.BeerPickHint:
                case PrologueStep.GoToLiving:
                case PrologueStep.ExploreLiving:
                case PrologueStep.Done:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Aviso extra "[F] Examinar bilhetes" perto da geladeira (somado ao do E, se houver).</summary>
        public string NotesPromptFor(PrologueTarget near) => !NotesOpen && near == PrologueTarget.Fridge && NotesAllowedIn(Step) ? "[F] Examinar bilhetes" : "";

        /// <summary>Distintivo, Celular e Foto brilham só na exploração da sala, sem close aberto e até serem examinados uma vez (por objeto).</summary>
        public bool GlowWanted(PrologueTarget kind) =>
            IsOnTable(kind)
            && Step == PrologueStep.ExploreLiving && !NotesOpen && !_examined.Contains(kind);


        /// <summary>Clique num bilhete do close: abre só ele.</summary>
        public void ZoomNote(string note)
        {
            if (!NotesOpen || ZoomedNote != null || note == null) return;
            ZoomedNote = note;
            NoteZoomChanged?.Invoke(note);
        }

        /// <summary>Do zoom de um bilhete de volta ao close dos três.</summary>
        public void UnzoomNote()
        {
            if (ZoomedNote == null) return;
            ZoomedNote = null;
            NoteZoomChanged?.Invoke(null);
        }

        public void CloseNotes()
        {
            if (!NotesOpen) return;
            ZoomedNote = null;
            NotesOpen = false;
            NotesViewChanged?.Invoke(false);
        }

        void Go(PrologueStep step)
        {
            Step = step;
            StepChanged?.Invoke(step);
        }

        public void Begin()
        {
            Go(PrologueStep.KitchenIntro);
            _startNode(PrologueNodes.Kitchen);
        }

        /// <summary>Começo direto numa cena adiante (menu de teste): as cenas 1 e 2 dadas como feitas.</summary>
        public void SkipToDone()
        {
            HasBeer = true;
            Go(PrologueStep.Done);
        }

        public void NotifyMoved()
        {
            if (Step == PrologueStep.WalkHint) Go(PrologueStep.FridgeHint);
        }

        public void NotifyBeerTaken() => HasBeer = true;

        public void NotifyEnteredLiving()
        {
            if (Step == PrologueStep.GoToLiving) Go(PrologueStep.ExploreLiving);
        }

        public void Interact(PrologueTarget near)
        {
            // E volta do zoom ou fecha os bilhetes, um passo por toque, e não faz mais nada (nem pega a cerveja)
            if (ZoomedNote != null) { UnzoomNote(); return; }
            if (NotesOpen) { CloseNotes(); return; }
            if (Step == PrologueStep.FridgeHint && near == PrologueTarget.Fridge)
            {
                Go(PrologueStep.FridgeScene);
                _startNode(PrologueNodes.Fridge);
            }
            else if (Step == PrologueStep.BeerPickHint && near == PrologueTarget.Fridge)
            {
                NotifyBeerTaken();
                BeerPicked?.Invoke();
                Go(PrologueStep.GoToLiving);
            }
            else if (Step == PrologueStep.PhotoReview)
            {
                Go(PrologueStep.Done); // E fecha o close da foto
            }
            else if (Step == PrologueStep.PhotoPickHint)
            {
                Go(PrologueStep.PhotoFront); // a foto já está em close: E a pega na mão e libera o giro
            }
        }

        public void Examine(PrologueTarget near)
        {
            if (NotesOpen) return;
            if (near == PrologueTarget.Fridge)
            {
                if (!NotesAllowedIn(Step)) return;
                NotesOpen = true;
                NotesViewChanged?.Invoke(true);
                return;
            }
            if (Step != PrologueStep.ExploreLiving && Step != PrologueStep.Done) return;
            if (near != PrologueTarget.None) _examined.Add(near);
            bool again = Step == PrologueStep.Done; // depois da cena da Bruna: repete as falas do Distintivo/Celular e só mostra a foto
            switch (near)
            {
                case PrologueTarget.Badge: _resume = Step; Go(PrologueStep.ExamineScene); _startNode(PrologueNodes.Badge); break;
                case PrologueTarget.Phone: _resume = Step; Go(PrologueStep.ExamineScene); _startNode(PrologueNodes.Phone); break;
                case PrologueTarget.Photo when again: Go(PrologueStep.PhotoReview); break;
                case PrologueTarget.Photo: Go(PrologueStep.PhotoDescription); _startNode(PrologueNodes.PhotoDescription); break;
            }
        }

        public void NotifyPhotoFlipped()
        {
            if (Step != PrologueStep.PhotoFront) return;
            Go(PrologueStep.PhotoScene);
            _startNode(PrologueNodes.Photo);
        }

        /// <summary>O nó do Yarn terminou: segue para o próximo passo.</summary>
        public void NodeCompleted(string node)
        {
            switch (Step)
            {
                case PrologueStep.KitchenIntro when node == PrologueNodes.Kitchen: Go(PrologueStep.WalkHint); break;
                case PrologueStep.FridgeScene when node == PrologueNodes.Fridge: Go(PrologueStep.BeerPickHint); break;
                case PrologueStep.ExamineScene: Go(_resume); break;
                case PrologueStep.PhotoDescription when node == PrologueNodes.PhotoDescription: Go(PrologueStep.PhotoPickHint); break;
                case PrologueStep.PhotoScene when node == PrologueNodes.Photo:
                    Go(PrologueStep.BrunaScene);
                    _startNode(PrologueNodes.Bruna);
                    break;
                case PrologueStep.BrunaScene when node == PrologueNodes.Bruna: Go(PrologueStep.Done); break;
            }
        }
    }
}
