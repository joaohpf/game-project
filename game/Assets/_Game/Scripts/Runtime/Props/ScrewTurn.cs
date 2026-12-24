using UnityEngine;

namespace Game.Props
{
    /// <summary>
    /// Girar o mouse em círculo para parafusar. Tolerante: soma quanto a direção do movimento vai virando (um círculo de qualquer
    /// tamanho, em qualquer lugar e sentido, vira 360°); tremida e vai-e-vem (meia-volta seca) não contam. Soltar guarda o progresso.
    /// </summary>
    public sealed class ScrewTurn
    {
        public const float Degrees = 720f;      // duas voltas
        const float MinMove = 2f, MaxTurn = 120f; // pixels e graus

        Vector2 _move, _last;

        public float Turned { get; private set; }
        public float Progress => Mathf.Clamp01(Turned / Degrees);
        public bool Done => Turned >= Degrees;

        public void Add(Vector2 delta)
        {
            _move += delta;
            if (_move.magnitude < MinMove) return;
            if (_last != Vector2.zero)
            {
                float turn = Vector2.Angle(_last, _move);
                if (turn <= MaxTurn) Turned += turn;
            }
            _last = _move;
            _move = Vector2.zero;
        }

        public void Release() => _move = _last = Vector2.zero;

        public void Reset()
        {
            Release();
            Turned = 0f;
        }
    }
}
