using UnityEngine;

namespace Game.Locations
{
    public enum NurseryState { Closed, Painting, Crib, Boxes }

    /// <summary>
    /// O quartinho troca de estado em tempo de jogo: fechado (escuro, cenas 1 a 5), em pintura e, na etapa C, pintado com o berço e
    /// com as caixas. Fora do fechado a porta fica aberta.
    /// </summary>
    public class NurseryStates : MonoBehaviour
    {
        [SerializeField] GameObject closed;   // bloco escuro com a colisão cheia
        [SerializeField] GameObject open;     // o que todo estado aberto tem (janela)
        [SerializeField] GameObject paint;    // as paredes pintáveis e o balde
        [SerializeField] GameObject painting; // coisas da pintura
        [SerializeField] GameObject crib, boxes; // o que sobra do berço e a cena 7 (luz fria)
        [SerializeField] GameObject sun;      // sol na janela: some na cena 7
        [SerializeField] Transform doorPivot;
        [SerializeField] Collider doorBlocker;
        [SerializeField] float openAngle = 90f; // SUPOSIÇÃO: para o corredor: aberta para dentro ela ocuparia o canto

        public NurseryState State { get; private set; }

        public void SetState(NurseryState state)
        {
            State = state;
            bool opened = state != NurseryState.Closed;
            closed.SetActive(!opened);
            open.SetActive(opened);
            paint.SetActive(opened);
            Show(painting, state == NurseryState.Painting);
            Show(crib, state == NurseryState.Crib);
            Show(boxes, state == NurseryState.Boxes);
            Show(sun, state != NurseryState.Boxes);
            doorPivot.localRotation = Quaternion.Euler(0f, opened ? openAngle : 0f, 0f);
            doorBlocker.enabled = !opened;
        }

        static void Show(GameObject go, bool on)
        {
            if (go != null) go.SetActive(on);
        }
    }
}
