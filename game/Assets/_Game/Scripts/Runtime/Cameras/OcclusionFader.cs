using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Cameras
{
    /// <summary>
    /// Com a câmera baixa, móveis e as paredes cortadas da frente podem tapar o Daniel. Os objetos candidatos que cruzam a reta
    /// câmera-Daniel ficam semitransparentes (material fantasma, cópia transparente do original) e voltam ao normal depois.
    /// Candidatos: renderers dos grupos passados no builder (móveis e paredes cortadas). Regra em tela: o retângulo do Daniel
    /// (volume 1,9 m) sobrepõe o da caixa do candidato e o candidato está mais perto da câmera.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public class OcclusionFader : MonoBehaviour
    {
        public const float GhostAlpha = 0.25f;

        [SerializeField] Transform target;
        [SerializeField] Transform[] candidateRoots;
        [SerializeField] Renderer[] extraTargets; // alvos de interação (geladeira): nunca viram fantasma e não ficam tapados
        [SerializeField] float fadeSpeed = 6f;
        [SerializeField] float marginNearTarget = 0.35f; // não conta o que está colado no Daniel (o chão e o móvel em que ele encosta)

        class Entry
        {
            public Renderer Renderer;
            public Material[] Originals, Ghosts;
            public float Alpha = 1f;
        }

        readonly List<Entry> _entries = new List<Entry>();
        readonly Dictionary<Renderer, Entry> _byRenderer = new Dictionary<Renderer, Entry>();
        readonly HashSet<Renderer> _blocking = new HashSet<Renderer>();
        readonly HashSet<Renderer> _extraSet = new HashSet<Renderer>();
        readonly List<Bounds> _focus = new List<Bounds>();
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
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (r.sharedMaterial == null) continue;
                    var e = new Entry { Renderer = r, Originals = r.sharedMaterials };
                    _entries.Add(e);
                    _byRenderer[r] = e;
                }
            }
        }

        /// <summary>Reta câmera-ponto cruza a caixa antes de chegar ao ponto (utilitário simples, mantido para testes).</summary>
        public static bool Blocks(Vector3 cameraPos, Vector3 targetPos, Bounds bounds, float margin)
        {
            var dir = targetPos - cameraPos;
            float len = dir.magnitude;
            if (len < 0.01f) return false;
            return bounds.IntersectRay(new Ray(cameraPos, dir / len), out float dist) && dist < len - margin;
        }

        /// <summary>Volume pé-cabeça do Daniel (1,9 m x 0,8 m), igual ao sprite no jogo.</summary>
        public static Bounds DanielBounds(Vector3 pos) => new Bounds(pos + Vector3.up * 0.95f, new Vector3(0.8f, 1.9f, 0.8f));

        /// <summary>Retângulo do bounds na viewport. Ponto atrás da câmera vira a tela inteira (cobre tudo).</summary>
        public static Rect ScreenRect(Camera cam, Bounds b)
        {
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            var c = b.center; var e = b.extents;
            for (int i = 0; i < 8; i++)
            {
                var p = c + new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z);
                var v = cam.WorldToViewportPoint(p);
                if (v.z < 0.05f) return new Rect(-10f, -10f, 20f, 20f);
                minX = Mathf.Min(minX, v.x); maxX = Mathf.Max(maxX, v.x);
                minY = Mathf.Min(minY, v.y); maxY = Mathf.Max(maxY, v.y);
            }
            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }

        /// <summary>O candidato tapa o alvo? Retângulos na tela se sobrepõem E o centro do candidato está mais perto da câmera (profundidade) que o centro do alvo menos a margem.</summary>
        public static bool Occludes(Camera cam, Bounds target, Bounds candidate, float margin)
        {
            if (!ScreenRect(cam, target).Overlaps(ScreenRect(cam, candidate))) return false;
            var fwd = cam.transform.forward;
            float dT = Vector3.Dot(target.center - cam.transform.position, fwd);
            float dC = Vector3.Dot(candidate.center - cam.transform.position, fwd);
            return dC < dT - margin;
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
            var danielBounds = DanielBounds(danielPos);
            // Alvos de interação (geladeira) perto do Daniel: também não podem ficar tapados
            _focus.Clear();
            if (extraTargets != null)
                foreach (var t in extraTargets)
                {
                    if (t == null || !t.gameObject.activeInHierarchy) continue;
                    var cp = t.bounds.ClosestPoint(danielPos);
                    if ((cp - danielPos).sqrMagnitude < InteractRange * InteractRange) _focus.Add(t.bounds);
                }
            _blocking.Clear();
            foreach (var e in _entries)
            {
                var r = e.Renderer;
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                bool hidden = r.shadowCastingMode == ShadowCastingMode.ShadowsOnly;
                bool block = false;
                if (!hidden && !_extraSet.Contains(r) && !r.bounds.Contains(danielPos + Vector3.up * 0.05f))
                {
                    block = Occludes(_cam, danielBounds, r.bounds, marginNearTarget);
                    for (int i = 0; !block && i < _focus.Count; i++) block = Occludes(_cam, _focus[i], r.bounds, marginNearTarget);
                }
                float goal = block ? GhostAlpha : 1f;
                if (block) _blocking.Add(r);
                if (Mathf.Approximately(e.Alpha, goal)) continue;
                e.Alpha = Mathf.MoveTowards(e.Alpha, goal, fadeSpeed * dt);
                Apply(e);
            }
        }

        void Apply(Entry e)
        {
            if (e.Alpha >= 0.99f)
            {
                e.Alpha = 1f;
                e.Renderer.sharedMaterials = e.Originals;
                return;
            }
            if (e.Ghosts == null) e.Ghosts = MakeGhosts(e.Originals);
            foreach (var g in e.Ghosts) SetAlpha(g, e.Alpha);
            e.Renderer.sharedMaterials = e.Ghosts;
        }

        static Material[] MakeGhosts(Material[] originals)
        {
            var list = new Material[originals.Length];
            for (int i = 0; i < originals.Length; i++)
            {
                var m = new Material(originals[i]) { name = originals[i].name + "_Fantasma", hideFlags = HideFlags.HideAndDontSave };
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0f);
                m.SetOverrideTag("RenderType", "Transparent");
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = (int)RenderQueue.Transparent;
                list[i] = m;
            }
            return list;
        }

        static void SetAlpha(Material m, float a)
        {
            var c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.white;
            c.a = a;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        }

        void OnDestroy()
        {
            foreach (var e in _entries)
            {
                if (e.Ghosts == null) continue;
                foreach (var g in e.Ghosts)
                {
                    if (g == null) continue;
                    if (Application.isPlaying) Destroy(g); else DestroyImmediate(g);
                }
            }
        }

        void OnDisable()
        {
            foreach (var e in _entries)
                if (e.Renderer != null && e.Alpha < 1f) { e.Alpha = 1f; e.Renderer.sharedMaterials = e.Originals; }
        }
    }
}
