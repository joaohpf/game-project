using UnityEngine;

namespace Game.Prologue
{
    /// <summary>Entradas do prólogo lidas uma vez por quadro. A implementação real usa o Input System; os testes usam uma falsa.</summary>
    public interface IPrologueInput
    {
        bool InteractPressed { get; }   // E
        Vector2 Move { get; }           // W A S D (empurrar o berço)
        bool InteractHeld { get; } // E segurado (barra de progresso)
        bool AdvanceKeyPressed { get; } // avançar fala só pelo teclado (durante a pintura o clique é do rolo)
        bool ExaminePressed { get; }    // F
        bool AdvancePressed { get; }    // E, Enter ou clique (avança a fala)
        int ChoicePressed { get; }      // 0 = nenhuma; 1 a 3 = teclas 1, 2, 3
        bool PointerHeld { get; }       // botão do mouse segurado (girar o objeto)
        Vector2 PointerDelta { get; }   // movimento do mouse no quadro
        bool ClickPressed { get; }      // botão esquerdo apertado neste quadro (escolher um bilhete)
        Vector2 PointerPosition { get; } // posição do mouse na tela, em pixels
    }
}
