using System.Collections.Generic;
using Game.Cameras;
using Game.Prologue;
using Game.Props;
using UnityEngine;

namespace Game.Examine
{
    /// <summary>
    /// Examinar objeto (MEC-03): o PRÓPRIO objeto 3D é trazido para a frente da câmera, flutuando no lado esquerdo-centro da tela
    /// (~60% da altura, levemente inclinado), com luz de examinar quente e suave; o jogo continua visível atrás (só uma vinheta leve).
    /// O mouse arrastando gira o objeto em Y (e um pouco em X) com inércia; virar mostra o verso. Serve para Distintivo, Celular e Foto.
    /// </summary>
    [DefaultExecutionOrder(100)] // depois da FollowCamera, que mexe na câmera no LateUpdate
    public class ExamineView : MonoBehaviour
    {
        public const float BackThreshold = -0.25f;   // produto escalar do lado da frente com a câmera abaixo disso = verso à vista
        public const float MaxPitch = 35f;

        [SerializeField] Camera viewCamera;
        [SerializeField] Light keyLight;
        [SerializeField] CanvasGroup vignette;
        [SerializeField] float heightFraction = 0.6f;
        [SerializeField] float distance = 3.2f;
        [SerializeField] Vector2 viewportCenter = new Vector2(0.3f, 0.5f);
        [SerializeField] float dragSpeed = 0.35f;
        [SerializeField] float inertiaDamping = 9f;
        [SerializeField] float vignetteAlpha = 0.55f;

        // zoom de um papel (bilhete): no meio da tela, limitado pela altura e pela largura
        public const float ZoomHeightFraction = 0.7f, ZoomWidthFraction = 0.8f;
        Vector2 _center;
        float _height, _width;

        Transform _pivot, _object;
        float _yaw, _pitch, _yawVelocity;
        bool _fadeIn;
        float _joltTime = -1f;
        const float JoltDuration = 0.7f;

        public IPrologueInput Input { get; set; }
        public bool IsOpen => _object != null;
        public bool Rotatable { get; private set; }
        public bool IsJolting => _joltTime >= 0f;
        public Transform Object => _object;
        public float Yaw => _yaw;

        /// <summary>Fração da altura da tela ocupada pelo objeto (projeta o limite dos renderers na câmera).</summary>
        public float ScreenHeightFraction()
        {
            if (!IsOpen || viewCamera == null) return 0f;
            float min = 1f, max = 0f;
            foreach (var corner in MeshCorners(_object))
            {
                float y = viewCamera.WorldToViewportPoint(corner).y;
                min = Mathf.Min(min, y); max = Mathf.Max(max, y);
            }
            return Mathf.Max(0f, max - min);
        }

        /// <summary>O verso do objeto está virado para a câmera? (o lado da frente é o -Z local do objeto.)</summary>
        public bool BackVisible => IsOpen && Vector3.Dot(_object.TransformDirection(Vector3.back), -viewCamera.transform.forward) < BackThreshold;

        /// <summary>Abre o close com uma cópia do objeto. 'baseEuler' é a pose inicial do objeto em relação à câmera (frente = -Z local).</summary>
        public void Open(Transform source, Vector3 baseEuler, float startYaw, float startPitch, bool rotatable) =>
            Show(source, baseEuler, startYaw, startPitch, rotatable, viewportCenter, heightFraction, float.PositiveInfinity);

        /// <summary>Um objeto chato sozinho, de frente, no meio da tela e o maior que couber.</summary>
        public void OpenZoom(Transform source) =>
            Show(source, Vector3.zero, 0f, 0f, false, new Vector2(0.5f, 0.5f), ZoomHeightFraction, ZoomWidthFraction);

        /// <summary>O ponto da tela (pixels) cai no retângulo que a parte ocupa? (o clone não tem colisores: vale a projeção)</summary>
        public bool ContainsScreenPoint(Transform part, Vector2 screen)
        {
            if (!IsOpen || part == null || viewCamera == null) return false;
            Place();
            Vector2 min = Vector2.positiveInfinity, max = Vector2.negativeInfinity;
            foreach (var corner in MeshCorners(part))
            {
                Vector2 p = viewCamera.WorldToScreenPoint(corner);
                min = Vector2.Min(min, p); max = Vector2.Max(max, p);
            }
            return screen.x >= min.x && screen.x <= max.x && screen.y >= min.y && screen.y <= max.y;
        }

        void Show(Transform source, Vector3 baseEuler, float startYaw, float startPitch, bool rotatable, Vector2 center, float height, float width)
        {
            DiscardObject(); // a vinheta fica como está: trocar de objeto não pisca a tela
            _center = center; _height = height; _width = width;
            _pivot = new GameObject("ExamePivo").transform;
            _pivot.SetParent(transform, false);
            var clone = Instantiate(source.gameObject, _pivot);
            clone.name = source.name + "_Exame";
            clone.SetActive(true);
            foreach (var c in clone.GetComponentsInChildren<Collider>()) DestroyImmediate(c);
            foreach (var g in clone.GetComponentsInChildren<PulseGlow>())
            {
                if (g.Aura != null) DestroyImmediate(g.Aura.gameObject); // o halo da mesa não vai para o close
                DestroyImmediate(g);
            }
            _object = clone.transform;
            _object.localPosition = Vector3.zero;
            _object.localRotation = Quaternion.Euler(baseEuler);
            _object.localScale = source.localScale;
            Frame();
            _yaw = startYaw; _pitch = startPitch; _yawVelocity = 0f;
            Rotatable = rotatable;
            _joltTime = -1f;
            if (keyLight != null) keyLight.enabled = true;
            _fadeIn = true;
            Place();
        }

        /// <summary>Escala o objeto até a fração pedida da tela (altura e, no zoom, largura) a 'distance' e centraliza os renderers no pivô.</summary>
        void Frame()
        {
            _pivot.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            _pivot.localScale = Vector3.one;
            var corners = MeshCorners(_object);
            if (corners.Count == 0) return;
            var bounds = new Bounds(corners[0], Vector3.zero);
            foreach (var c in corners) bounds.Encapsulate(c);
            float viewHeight = 2f * distance * Mathf.Tan(viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float scale = _height * viewHeight / Mathf.Max(0.001f, bounds.size.y);
            if (!float.IsInfinity(_width)) scale = Mathf.Min(scale, _width * viewHeight * viewCamera.aspect / Mathf.Max(0.001f, bounds.size.x));
            _object.localPosition -= bounds.center;
            _pivot.localScale = Vector3.one * scale;
        }

        /// <summary>Cantos (no mundo) da caixa de cada malha do objeto: caixa orientada, exata mesmo com o objeto girado.</summary>
        static List<Vector3> MeshCorners(Transform root)
        {
            var list = new List<Vector3>();
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.sharedMesh == null) continue;
                var b = mf.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                    list.Add(mf.transform.TransformPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))));
            }
            return list;
        }

        static void Discard(GameObject go)
        {
            if (Application.isPlaying) Destroy(go);
            else DestroyImmediate(go); // nos testes do EditMode
        }

        void DiscardObject()
        {
            if (_pivot != null) Discard(_pivot.gameObject);
            _pivot = null; _object = null;
        }

        public void SetRotatable(bool on) => Rotatable = on;

        public void Close()
        {
            DiscardObject();
            _fadeIn = false;
            Rotatable = false;
            _joltTime = -1f;
            if (keyLight != null) keyLight.enabled = false;
            if (vignette != null) vignette.alpha = 0f;
        }

        /// <summary>Tranco do pulso: o objeto treme e escorrega (quase cai) e volta. A câmera também leva um tranco curto.</summary>
        public void Jolt()
        {
            _joltTime = 0f;
            var follow = viewCamera != null ? viewCamera.GetComponent<FollowCamera>() : null;
            if (follow != null) follow.Kick(0.18f, 0.5f);
        }

        /// <summary>Gira pelo movimento do mouse (em pixels). Público para os testes.</summary>
        public void ApplyDrag(Vector2 delta)
        {
            if (!IsOpen || !Rotatable) return;
            _yawVelocity = -delta.x * dragSpeed * 0.5f / Mathf.Max(Time.unscaledDeltaTime, 0.008f); // inércia leve: só metade da velocidade do arrasto
            _yaw -= delta.x * dragSpeed;
            _pitch = Mathf.Clamp(_pitch + delta.y * dragSpeed * 0.4f, -MaxPitch, MaxPitch);
        }

        public void Tick(float dt)
        {
            if (!IsOpen) return;
            if (Input != null && Rotatable)
            {
                if (Input.PointerHeld) ApplyDrag(Input.PointerDelta);
                else
                {
                    _yaw += _yawVelocity * dt; // inércia leve depois de soltar
                    _yawVelocity = Mathf.MoveTowards(_yawVelocity, 0f, Mathf.Abs(_yawVelocity) * inertiaDamping * dt + 1f * dt);
                }
            }
            if (_joltTime >= 0f)
            {
                _joltTime += dt;
                if (_joltTime >= JoltDuration) _joltTime = -1f;
            }
            if (vignette != null) vignette.alpha = Mathf.MoveTowards(vignette.alpha, _fadeIn ? vignetteAlpha : 0f, dt * 3f);
            Place();
        }

        void Update() => Tick(Time.unscaledDeltaTime);

        void LateUpdate() => Place();

        void Place()
        {
            if (!IsOpen || viewCamera == null) return;
            var ct = viewCamera.transform;
            var pos = viewCamera.ViewportToWorldPoint(new Vector3(_center.x, _center.y, distance));
            var rot = ct.rotation * Quaternion.Euler(_pitch, _yaw, 0f);
            if (_joltTime >= 0f)
            {
                float t = _joltTime / JoltDuration;
                float slip = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t));
                pos += FollowCamera.KickOffset(0.12f, t, ct.right, ct.up) - ct.up * 0.35f * slip;
                rot *= Quaternion.Euler(0f, 0f, 22f * slip);
            }
            _pivot.SetPositionAndRotation(pos, rot);
            if (keyLight != null)
                keyLight.transform.position = pos + ct.forward * -1.6f + ct.up * 1.3f + ct.right * -0.9f; // luz quente de cima-esquerda, do lado da câmera
        }
    }
}
