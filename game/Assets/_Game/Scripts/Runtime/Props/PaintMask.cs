using UnityEngine;

namespace Game.Props
{
    /// <summary>
    /// O que já foi pintado de uma parede, numa grade pequena. C# puro: carimbos do rolo (borda irregular), falhas quando a tinta
    /// acaba e a cobertura, sem alocação por carimbo.
    /// </summary>
    public sealed class PaintMask
    {
        public readonly int Width, Height;
        readonly bool[] _painted, _hole;
        int _count, _holes;

        public PaintMask(int width, int height)
        {
            Width = width;
            Height = height;
            _painted = new bool[width * height];
            _hole = new bool[width * height];
        }

        public float Coverage => _count / (float)(_painted.Length - _holes);

        /// <summary>Tira um retângulo (em pixels) da parede: a janela. Não se pinta nem conta na cobertura.</summary>
        public void Exclude(Rect r)
        {
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    int i = y * Width + x;
                    if (_hole[i] || !r.Contains(new Vector2(x + 0.5f, y + 0.5f))) continue;
                    _hole[i] = true;
                    _holes++;
                }
        }
        public bool this[int i] => _painted[i];
        public int Length => _painted.Length;

        static float Noise(int x, int y)
        {
            unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (h & 1023) / 1023f; }
        }

        /// <summary>Carimbo centrado em (x, y), em pixels. 'strength' de 0 a 1: abaixo de 1 o rolo falha em riscos.</summary>
        public bool Stamp(float x, float y, float halfWidth, float halfHeight, float strength)
        {
            if (strength <= 0f) return false;
            bool changed = false;
            int y0 = Mathf.Max(0, Mathf.FloorToInt(y - halfHeight - 2f)), y1 = Mathf.Min(Height - 1, Mathf.CeilToInt(y + halfHeight + 2f));
            for (int py = y0; py <= y1; py++)
            {
                float edge = halfWidth + (Noise(py / 3, 7) - 0.5f) * 3f; // borda de rolo, não de régua
                int x0 = Mathf.Max(0, Mathf.FloorToInt(x - edge)), x1 = Mathf.Min(Width - 1, Mathf.CeilToInt(x + edge));
                for (int px = x0; px <= x1; px++)
                {
                    int i = py * Width + px;
                    if (_painted[i] || _hole[i] || Mathf.Abs(px - x) > edge) continue;
                    if (Mathf.Abs(py - y) > halfHeight + (Noise(px / 3, 11) - 0.5f) * 3f) continue;
                    if (strength < 1f && Noise(px / 2, 3) * 0.85f + Noise(px, py) * 0.15f > strength) continue;
                    _painted[i] = true;
                    _count++;
                    changed = true;
                }
            }
            return changed;
        }

        /// <summary>Completa uma fração do que falta, espalhada (o acabamento suave).</summary>
        public void Fill(float upTo)
        {
            for (int i = 0; i < _painted.Length; i++)
                if (!_painted[i] && !_hole[i] && Noise(i % Width, i / Width) <= upTo) { _painted[i] = true; _count++; }
        }
    }

    /// <summary>A tinta que há no rolo: gasta por metro pintado e vai falhando perto do fim.</summary>
    public sealed class RollerLoad
    {
        public const float Meters = 7f;  // quanto um mergulho rende
        public const float Weak = 0.35f; // daqui para baixo o traço falha

        public float Level { get; private set; }
        public float Strength => Level >= Weak ? 1f : Level / Weak;
        public void Dip() => Level = 1f;
        public void Use(float meters) => Level = Mathf.Max(0f, Level - meters / Meters);
    }
}
