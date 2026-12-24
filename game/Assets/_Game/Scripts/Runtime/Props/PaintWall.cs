using UnityEngine;

namespace Game.Props
{
    /// <summary>
    /// Uma parede pintável. O transform fica no canto de baixo à esquerda de quem pinta, com +Z para dentro da parede. A pintura
    /// vale para a parede inteira; fora do enquadramento as paredes cortadas mostram só o pedaço de baixo (como o resto da casa).
    /// </summary>
    public class PaintWall : MonoBehaviour
    {
        public const float PixelsPerMeter = 48f;
        public const float RollerHalfWidth = 0.18f, RollerHalfHeight = 0.12f;
        public const float CompleteAt = 0.85f, FinishSeconds = 1f;

        [SerializeField] Vector2 size;        // metros (largura, altura)
        [SerializeField] float shownHeight;   // altura visível com a parede cortada
        [SerializeField] Renderer surface;    // quad da tinta
        [SerializeField] GameObject backing;  // o resto da parede, só no enquadramento
        [SerializeField] Transform standSpot, bucketSpot;
        [SerializeField] Rect hole;           // janela, em metros na parede (vazio = sem)
        [SerializeField] Transform keep;      // o que está na parede e continua visível no enquadramento

        PaintMask _mask;
        Texture2D _texture;
        Color32[] _pixels;
        bool _dirty, _framed, _finishing;
        float _finish;

        public Vector2 Size => size;
        public float ShownHeight => shownHeight;
        public Transform StandSpot => standSpot;
        public Transform BucketSpot => bucketSpot;
        public Rect Hole => hole;
        public Transform Keep => keep;
        public PaintMask Mask => _mask ?? (_mask = CreateMask());
        public float Coverage => Mask.Coverage;

        PaintMask CreateMask()
        {
            var mask = new PaintMask(Mathf.CeilToInt(size.x * PixelsPerMeter), Mathf.CeilToInt(size.y * PixelsPerMeter));
            if (hole.width > 0f) mask.Exclude(new Rect(hole.position * PixelsPerMeter, hole.size * PixelsPerMeter));
            return mask;
        }

        /// <summary>Já pintada por inteiro (começo pelo menu).</summary>
        public void Fill()
        {
            Mask.Fill(1f);
            Apply();
            Upload();
        }

        /// <summary>Ponto do mundo na parede, u e v de 0 a 1 (v = 0 embaixo).</summary>
        public Vector3 PointAt(float u, float v) => transform.position + transform.right * (u * size.x) + transform.up * (v * size.y);

        /// <summary>Onde o raio do mouse bate, em metros na parede; false se fora dela.</summary>
        public bool Hit(Ray ray, out Vector2 at)
        {
            at = default;
            if (!new Plane(transform.forward, transform.position).Raycast(ray, out float d)) return false;
            var local = transform.InverseTransformPoint(ray.GetPoint(d));
            at = new Vector2(local.x, local.y);
            return at.x >= -RollerHalfWidth && at.x <= size.x + RollerHalfWidth && at.y >= -RollerHalfHeight && at.y <= size.y + RollerHalfHeight;
        }

        /// <summary>Passa o rolo de 'from' até 'to' (metros), gastando a tinta dele.</summary>
        public void Roll(Vector2 from, Vector2 to, RollerLoad load)
        {
            float length = (to - from).magnitude;
            int steps = Mathf.Max(1, Mathf.CeilToInt(length / 0.04f));
            for (int i = 1; i <= steps; i++)
            {
                var p = Vector2.Lerp(from, to, i / (float)steps) * PixelsPerMeter;
                _dirty |= Mask.Stamp(p.x, p.y, RollerHalfWidth * PixelsPerMeter, RollerHalfHeight * PixelsPerMeter, load.Strength);
                load.Use(length / steps);
            }
        }

        /// <summary>Completa o que falta, aos poucos.</summary>
        public void Finish() => _finishing = true;

        public void SetFramed(bool framed)
        {
            _framed = framed;
            if (backing != null) backing.SetActive(framed);
            Apply();
        }

        void Awake() => Apply();

        void Apply()
        {
            if (surface == null) return;
            float h = _framed ? size.y : shownHeight;
            var quad = surface.transform;
            quad.localScale = new Vector3(size.x, h, 1f);
            quad.localPosition = new Vector3(size.x / 2f, h / 2f, -0.006f);
            var block = new MaterialPropertyBlock();
            if (_texture == null)
            {
                _texture = new Texture2D(Mask.Width, Mask.Height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
                _pixels = new Color32[Mask.Length];
                Upload();
            }
            block.SetTexture("_BaseMap", _texture);
            block.SetVector("_BaseMap_ST", new Vector4(1f, h / size.y, 0f, 0f));
            surface.SetPropertyBlock(block);
        }

        void Upload()
        {
            for (int i = 0; i < _pixels.Length; i++)
            {
                if (!Mask[i]) { _pixels[i] = default; continue; }
                // baunilha com listras de rolo, levemente desiguais
                int x = i % Mask.Width, y = i / Mask.Width;
                float shade = 0.965f + 0.035f * Mathf.Sin(x * 0.55f) * Mathf.Sin(x * 0.13f + y * 0.031f);
                _pixels[i] = new Color32((byte)(246 * shade), (byte)(222 * shade), (byte)(150 * shade), 255);
            }
            _texture.SetPixels32(_pixels);
            _texture.Apply(false);
            _dirty = false;
        }

        /// <summary>Um quadro: acabamento suave e envio da textura se algo mudou.</summary>
        public void Tick(float dt)
        {
            if (_finishing)
            {
                _finish += dt / FinishSeconds;
                Mask.Fill(_finish);
                _dirty = true;
                _finishing = _finish < 1f;
            }
            if (_dirty && _texture != null) Upload();
        }

        void Update() => Tick(Time.deltaTime);

        void OnDestroy()
        {
            if (_texture == null) return;
            if (Application.isPlaying) Destroy(_texture); else DestroyImmediate(_texture);
        }
    }
}
