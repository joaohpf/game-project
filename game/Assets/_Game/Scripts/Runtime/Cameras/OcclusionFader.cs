using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Cameras
{
    /// <summary>
    /// Com a câmera baixa, móveis e as paredes cortadas da frente podem tapar o Daniel. Só fica semitransparente (material fantasma, cópia
    /// transparente do original) o que tapa DE VERDADE: raios da câmera para vários pontos do corpo do Daniel (e da frente da geladeira,
    /// quando ele está perto) contra as caixas dos renderers, com um mínimo de pontos tapados. As peças de um mesmo móvel somam os pontos
    /// e somem juntas. O que está encostado nas paredes do fundo (norte e oeste), como o armário alto, nunca fica transparente.
    /// Os fantasmas são um por material original (compartilhados entre as peças), criados no começo e desenhados uma vez pelo
    /// SceneWarmUp: criar e carregar na hora em que algo tapava o Daniel engasgava a primeira passada por cada lugar.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public class OcclusionFader : MonoBehaviour
    {
        public const float GhostAlpha = 0.25f;
        const int FadeSteps = 4; // degraus de alfa entre o opaco e o fantasma (o fade dura ~0,1 s)

        [SerializeField] Transform target;
        [SerializeField] Transform[] candidateRoots;
        [SerializeField] Transform[] vanishRoots;  // portas do 2º andar: somem de vez (fantasmas sobrepostos deixavam um vulto)
        const float VanishMargin = 0.05f;          // a porta colada no Daniel também conta
        [SerializeField] Renderer[] extraTargets; // alvos de interação (geladeira): nunca viram fantasma e não ficam tapados
        [SerializeField] float fadeSpeed = 6f;
        [SerializeField] float marginNearTarget = 0.35f; // não conta o que está colado no Daniel (o chão e o móvel em que ele encosta)
        [SerializeField] float backZoneZ = 2.45f;        // o que começa daqui para o norte está na parede do fundo (gravado pelo builder)
        [SerializeField] float backZoneX = -7.35f;       // o que termina daqui para o oeste está na parede oeste (gravado pelo builder)

        /// <summary>Pontos tapados (de 15 no corpo, de 12 na geladeira) para o móvel contar como "na frente".</summary>
        public const int MinCovered = 2;
        const int BodyPoints = 15, FridgePoints = 12;

        class Entry
        {
            public Renderer Renderer;
            public Material[] Originals;
            public Material[][] Ghosts; // por degrau de alfa, do quase opaco ao fantasma
            public float Alpha = 1f;
            public bool Vanishes;
            public int Piece; // móvel a que pertence (filho direto do grupo candidato)
        }

        readonly List<Entry> _entries = new List<Entry>();
        readonly Dictionary<Renderer, Entry> _byRenderer = new Dictionary<Renderer, Entry>();
        readonly Dictionary<Material, Material[]> _ghostsByMaterial = new Dictionary<Material, Material[]>(); // original -> um por degrau
        readonly HashSet<Renderer> _blocking = new HashSet<Renderer>();
        readonly HashSet<Renderer> _extraSet = new HashSet<Renderer>();
        readonly Vector3[] _points = new Vector3[BodyPoints + FridgePoints];
        readonly List<int> _pieceMask = new List<int>();

        /// <summary>Quantos renderers passaram pelo teste de raios no último Tick (o teste de desempenho confere).</summary>
        public int RayTestsLastTick { get; private set; }
        Camera _cam;
        bool _collected;
        const float InteractRange = 2.5f;

        public int BlockingCount => _blocking.Count;

        public bool IsFaded(Renderer r) => _byRenderer.TryGetValue(r, out var e) && e.Alpha < 0.99f;

        void Collect()
        {
            _collected = true;
            if (extraTargets != null) foreach (var t in extraTargets) if (t != null) _extraSet.Add(t);
            if (candidateRoots == null) return;
            foreach (var root in candidateRoots)
            {
                if (root == null) continue;
                var pieces = new Dictionary<Transform, int>();
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (r.sharedMaterial == null) continue;
                    var top = r.transform;
                    while (top != root && top.parent != root) top = top.parent;
                    if (!pieces.TryGetValue(top, out int piece))
                    {
                        piece = _pieceMask.Count;
                        _pieceMask.Add(0);
                        pieces[top] = piece;
                    }
                    var e = new Entry { Renderer = r, Originals = r.sharedMaterials, Piece = piece, Vanishes = Under(r.transform, vanishRoots) };
                    e.Ghosts = GhostsFor(e.Originals);
                    _entries.Add(e);
                    _byRenderer[r] = e;
                }
            }
        }

        static bool Under(Transform t, Transform[] roots)
        {
            if (roots != null)
                foreach (var root in roots)
                    if (root != null && t.IsChildOf(root)) return true;
            return false;
        }

        Material[][] GhostsFor(Material[] originals)
        {
            var steps = new Material[FadeSteps][];
            for (int s = 0; s < FadeSteps; s++) steps[s] = new Material[originals.Length];
            for (int i = 0; i < originals.Length; i++)
            {
                var original = originals[i];
                if (original == null) continue;
                if (!_ghostsByMaterial.TryGetValue(original, out var levels))
                {
                    levels = new Material[FadeSteps];
                    for (int s = 0; s < FadeSteps; s++) levels[s] = MakeGhost(original, Mathf.Lerp(1f, GhostAlpha, (s + 1f) / FadeSteps));
                    _ghostsByMaterial[original] = levels;
                }
                for (int s = 0; s < FadeSteps; s++) steps[s][i] = levels[s];
            }
            return steps;
        }

        void Start()
        {
            if (!_collected) Collect();
        }

        /// <summary>Desenha com todos os candidatos já fantasmas e devolve os materiais (o aquecimento do começo usa).</summary>
        public void DrawGhosts(System.Action draw)
        {
            if (!_collected) Collect();
            foreach (var e in _entries) e.Renderer.sharedMaterials = e.Ghosts[FadeSteps - 1];
            draw();
            foreach (var e in _entries) e.Renderer.sharedMaterials = e.Originals;
        }

        /// <summary>Reta câmera-ponto cruza a caixa antes de chegar ao ponto.</summary>
        public static bool Blocks(Vector3 cameraPos, Vector3 targetPos, Bounds bounds, float margin)
        {
            var dir = targetPos - cameraPos;
            float len = dir.magnitude;
            if (len < 0.01f) return false;
            return bounds.IntersectRay(new Ray(cameraPos, dir / len), out float dist) && dist < len - margin;
        }

        void LateUpdate() => Tick(Time.deltaTime);

        /// <summary>Um passo do fade (público para os testes simularem quadros). Renderers escondidos pelo HouseFacadeToggle (só sombra) nunca tapam e voltam ao normal.</summary>
        public void Tick(float dt)
        {
            if (target == null) return;
            if (_cam == null) _cam = GetComponent<Camera>();
            if (_cam == null) return;
            if (!_collected) Collect();
            var danielPos = target.position;
            var camPos = _cam.transform.position;
            int count = FillPoints(danielPos, _cam.transform.right);
            var region = new Bounds(camPos, Vector3.zero); // nada fora desta caixa cruza os raios
            for (int i = 0; i < count; i++) region.Encapsulate(_points[i]);

            RayTestsLastTick = 0;
            for (int i = 0; i < _pieceMask.Count; i++) _pieceMask[i] = 0;
            foreach (var e in _entries)
            {
                if (!CanFade(e.Renderer)) continue;
                var bounds = e.Renderer.bounds;
                if (!region.Intersects(bounds) || bounds.Contains(danielPos + Vector3.up * 0.05f)) continue;
                RayTestsLastTick++;
                _pieceMask[e.Piece] |= CoveredPoints(camPos, bounds, count, e.Vanishes ? VanishMargin : marginNearTarget);
            }

            _blocking.Clear();
            foreach (var e in _entries)
            {
                var r = e.Renderer;
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                int mask = _pieceMask[e.Piece];
                bool block = CanFade(r) && (Count(mask & ((1 << BodyPoints) - 1)) >= MinCovered || Count(mask >> BodyPoints) >= MinCovered);
                float goal = !block ? 1f : e.Vanishes ? 0f : GhostAlpha;
                if (block) _blocking.Add(r);
                if (Mathf.Approximately(e.Alpha, goal)) continue;
                e.Alpha = Mathf.MoveTowards(e.Alpha, goal, fadeSpeed * dt);
                Apply(e);
            }
        }

        bool CanFade(Renderer r)
        {
            if (r == null || !r.enabled || !r.gameObject.activeInHierarchy || r.shadowCastingMode == ShadowCastingMode.ShadowsOnly) return false;
            if (_extraSet.Contains(r)) return false;
            var b = r.bounds;
            return b.min.z < backZoneZ && b.max.x > backZoneX;
        }

        /// <summary>15 pontos no corpo do Daniel e, com ele perto, 12 na frente (lado sul) da geladeira.</summary>
        int FillPoints(Vector3 danielPos, Vector3 cameraRight)
        {
            int n = 0;
            foreach (float y in BodyHeights)
                for (int x = -1; x <= 1; x++) _points[n++] = danielPos + Vector3.up * y + cameraRight * (x * 0.3f);
            if (!FridgeBounds(out var fridge) || (fridge.ClosestPoint(danielPos) - danielPos).sqrMagnitude >= InteractRange * InteractRange) return n;
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 3; x++)
                    _points[n++] = new Vector3(Mathf.Lerp(fridge.min.x + 0.1f, fridge.max.x - 0.1f, x / 2f), Mathf.Lerp(fridge.min.y + 0.25f, fridge.max.y - 0.2f, y / 3f), fridge.min.z);
            return n;
        }

        static readonly float[] BodyHeights = { 0.2f, 0.55f, 0.9f, 1.3f, 1.7f };

        bool FridgeBounds(out Bounds bounds)
        {
            bounds = default;
            bool any = false;
            if (extraTargets == null) return false;
            foreach (var t in extraTargets)
            {
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                if (!any) { bounds = t.bounds; any = true; }
                else bounds.Encapsulate(t.bounds);
            }
            return any;
        }

        /// <summary>Máscara dos pontos que a caixa esconde: o raio entra nela antes de chegar ao ponto (menos a margem).</summary>
        int CoveredPoints(Vector3 camPos, Bounds bounds, int count, float margin)
        {
            int mask = 0;
            for (int i = 0; i < count; i++)
                if (Blocks(camPos, _points[i], bounds, margin)) mask |= 1 << i;
            return mask;
        }

        static int Count(int mask)
        {
            int n = 0;
            for (; mask != 0; mask &= mask - 1) n++;
            return n;
        }

        void Apply(Entry e)
        {
            if (e.Alpha >= 0.99f) e.Alpha = 1f;
            int step = Mathf.Clamp(Mathf.RoundToInt((1f - e.Alpha) / (1f - GhostAlpha) * FadeSteps), 0, FadeSteps);
            e.Renderer.sharedMaterials = step == 0 ? e.Originals : e.Ghosts[step - 1];
            if (e.Vanishes) e.Renderer.forceRenderingOff = e.Alpha <= 0.01f;
        }

        static Material MakeGhost(Material original, float alpha)
        {
            var m = new Material(original) { name = original.name + "_Fantasma", hideFlags = HideFlags.HideAndDontSave };
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            if (m.HasProperty("_BaseColor"))
            {
                var c = m.GetColor("_BaseColor");
                c.a = alpha;
                m.SetColor("_BaseColor", c);
            }
            return m;
        }

        void OnDestroy()
        {
            foreach (var levels in _ghostsByMaterial.Values)
                foreach (var g in levels)
                {
                    if (g == null) continue;
                    if (Application.isPlaying) Destroy(g); else DestroyImmediate(g);
                }
        }

        void OnDisable()
        {
            foreach (var e in _entries)
                if (e.Renderer != null && e.Alpha < 1f) { e.Alpha = 1f; Apply(e); } // materiais e porta sumida
        }
    }
}
