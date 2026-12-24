using System.Collections.Generic;
using UnityEngine;

namespace Game.Props
{
    /// <summary>
    /// Empurrar e puxar o berço, visto de cima (x, z). Berço e Daniel andam juntos; nenhum dos dois sai do cômodo nem entra num
    /// obstáculo. Cada eixo é tentado em separado, para deslizar na parede em vez de travar.
    /// </summary>
    public static class CribPush
    {
        public const float Radius = 0.26f, Speed = 1.1f, Reach = 0.45f;
        const float Skin = 0.03f;

        public static Rect Footprint(Vector2 center, Vector2 half) => new Rect(center - half, half * 2f);

        static bool Inside(Rect room, Rect r) => r.xMin >= room.xMin - 1e-4f && r.xMax <= room.xMax + 1e-4f && r.yMin >= room.yMin - 1e-4f && r.yMax <= room.yMax + 1e-4f;

        public static float Gap(Rect r, Vector2 p) => Vector2.Distance(p, new Vector2(Mathf.Clamp(p.x, r.xMin, r.xMax), Mathf.Clamp(p.y, r.yMin, r.yMax)));

        public static bool PersonFits(Rect room, IReadOnlyList<Rect> obstacles, Vector2 p)
        {
            if (!Inside(room, Footprint(p, Vector2.one * Radius))) return false;
            for (int i = 0; i < obstacles.Count; i++) if (Gap(obstacles[i], p) < Radius - 1e-4f) return false; // sem foreach: não aloca
            return true;
        }

        public static bool CribFits(Rect room, IReadOnlyList<Rect> obstacles, Vector2 center, Vector2 half)
        {
            var r = Footprint(center, half);
            if (!Inside(room, r)) return false;
            for (int i = 0; i < obstacles.Count; i++) if (obstacles[i].Overlaps(r)) return false;
            return true;
        }

        /// <summary>Quanto os dois andam de fato quando se pede 'delta'.</summary>
        public static Vector2 Move(Rect room, IReadOnlyList<Rect> obstacles, Vector2 crib, Vector2 half, Vector2 person, Vector2 delta)
        {
            var moved = Vector2.zero;
            int steps = Mathf.Max(1, Mathf.CeilToInt(delta.magnitude / 0.02f));
            for (int i = 0; i < steps; i++)
                for (int side = 0; side < 2; side++) // um eixo de cada vez
                {
                    var axis = side == 0 ? new Vector2(delta.x / steps, 0f) : new Vector2(0f, delta.y / steps);
                    var next = moved + axis;
                    if (axis != Vector2.zero && CribFits(room, obstacles, crib + next, half) && PersonFits(room, obstacles, person + next)) moved = next;
                }
            return moved;
        }

        /// <summary>O lado do berço, livre, mais perto de onde a pessoa está; false se ela está longe.</summary>
        public static bool Grab(Rect room, IReadOnlyList<Rect> obstacles, Vector2 crib, Vector2 half, Vector2 person, out Vector2 spot)
        {
            spot = person;
            var r = Footprint(crib, half);
            if (Gap(r, person) > Reach) return false;
            float best = float.MaxValue, away = Radius + Skin;
            float x = Mathf.Clamp(person.x, r.xMin, r.xMax), y = Mathf.Clamp(person.y, r.yMin, r.yMax);
            foreach (var side in new[] { new Vector2(r.xMin - away, y), new Vector2(r.xMax + away, y), new Vector2(x, r.yMin - away), new Vector2(x, r.yMax + away) })
            {
                float d = (side - person).sqrMagnitude;
                if (d >= best || !PersonFits(room, obstacles, side)) continue;
                best = d;
                spot = side;
            }
            return best < float.MaxValue;
        }
    }
}
