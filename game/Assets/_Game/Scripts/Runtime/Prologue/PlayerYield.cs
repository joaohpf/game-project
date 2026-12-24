using UnityEngine;

namespace Game.Prologue
{
    /// <summary>
    /// Quem anda por rota e encontra o Daniel no caminho espera um pouco por ele; passado o limite segue mesmo assim (e por um
    /// tempo não volta a esperar), para a história nunca travar.
    /// </summary>
    public sealed class PlayerYield
    {
        // SUPOSIÇÃO: distância e tempos
        public const float Distance = 0.75f, MaxWait = 2.5f, Grace = 2f;

        float _waited, _grace;

        /// <summary>O Daniel está perto, no mesmo andar e à frente?</summary>
        public static bool InTheWay(Vector3 walker, Vector3 next, Vector3 player)
        {
            var to = player - walker;
            if (Mathf.Abs(to.y) > 1f) return false;
            var heading = next - walker;
            to.y = 0f;
            heading.y = 0f;
            return to.sqrMagnitude < Distance * Distance && Vector3.Dot(heading, to) > 0f;
        }

        /// <summary>Um quadro; true = esperar parado.</summary>
        public bool Wait(bool inTheWay, float dt)
        {
            if (_grace > 0f) { _grace -= dt; return false; }
            if (!inTheWay) { _waited = 0f; return false; }
            _waited += dt;
            if (_waited < MaxWait) return true;
            _waited = 0f;
            _grace = Grace;
            return false;
        }
    }
}
