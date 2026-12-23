using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Props
{
    /// <summary>
    /// Contorno claro em volta da silhueta do objeto selecionado. Redesenha as malhas dele sem criar objetos (nada de collider,
    /// sombra, clone no close ou OcclusionFader): a máscara marca a silhueta no stencil e 8 cópias deslocadas na tela pintam só fora dela.
    /// Funciona também em quads e malhas chatas.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class SelectionOutline : MonoBehaviour
    {
        [SerializeField] Material mask;
        [SerializeField] Material border;
        [SerializeField] Color color = new Color(1f, 0.95f, 0.8f, 1f);
        [SerializeField, Tooltip("Espessura em pixels numa tela de 1080 de altura.")] float thickness = 4f;
        [SerializeField] float speed = 4f;
        [SerializeField, Tooltip("Fio escuro por fora do creme, para ler sobre o halo, a madeira e o tapete (não pulsa).")] Material rim;
        [SerializeField] Color rimColor = new Color(0.12f, 0.07f, 0.03f, 1f);
        [SerializeField] float rimThickness = 2f;

        [Header("Brilho do objeto selecionado (fração do brilho normal)")]
        [SerializeField, Range(0f, 1f)] float selectedEmission = 0.06f;
        [SerializeField, Range(0f, 1f)] float selectedHalo = 0.3f;

        public float SelectedEmission => selectedEmission;
        public float SelectedHalo => selectedHalo;

        static readonly int OffsetId = Shader.PropertyToID("_Offset");
        static readonly int ColorId = Shader.PropertyToID("_Color");
        readonly List<MeshFilter> _meshes = new List<MeshFilter>();
        MaterialPropertyBlock _block;
        Transform _target;

        public Transform Target => _target;

        /// <summary>Passa a contornar 'target'; null apaga.</summary>
        public void Point(Transform target)
        {
            if (target == _target) return;
            _target = target;
            _meshes.Clear();
            if (target == null) return;
            var glow = target.GetComponent<PulseGlow>();
            foreach (var mf in target.GetComponentsInChildren<MeshFilter>())
                if (mf.sharedMesh != null && mf.GetComponent<MeshRenderer>() != null && (glow == null || mf.transform != glow.Aura)) // o halo não é silhueta
                    _meshes.Add(mf);
        }

        /// <summary>Envia os desenhos deste quadro (o LateUpdate usa Time.time; o teste de render chama direto).</summary>
        public void Draw(float time)
        {
            if (_target == null) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            float alpha = Mathf.Lerp(0.8f, 1f, 0.5f + 0.5f * Mathf.Sin(time * speed));
            _block.SetColor(ColorId, new Color(color.r, color.g, color.b, alpha));
            _block.SetVector(OffsetId, Vector4.zero);
            Submit(mask);
            DrawRing(border, thickness);
            _block.SetColor(ColorId, rimColor);
            DrawRing(rim, thickness + rimThickness); // só pinta o que o creme não marcou no stencil
        }

        void DrawRing(Material material, float offset)
        {
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                _block.SetVector(OffsetId, new Vector4(Mathf.Cos(a), Mathf.Sin(a), 0f, 0f) * offset);
                Submit(material);
            }
        }

        void Submit(Material material)
        {
            var parameters = new RenderParams(material)
            {
                camera = Camera.main,
                matProps = _block,
                layer = gameObject.layer,
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = false
            };
            foreach (var mf in _meshes)
                for (int s = 0; s < mf.sharedMesh.subMeshCount; s++)
                    Graphics.RenderMesh(parameters, mf.sharedMesh, s, mf.transform.localToWorldMatrix);
        }

        void LateUpdate() => Draw(Time.time);
    }
}
