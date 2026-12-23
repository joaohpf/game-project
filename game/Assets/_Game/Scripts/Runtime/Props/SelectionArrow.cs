using UnityEngine;
using UnityEngine.UI;

namespace Game.Props
{
    /// <summary>Setinha com o nome do objeto selecionado: flutua sobre ele, sobe e desce e fica virada para a câmera.</summary>
    [DefaultExecutionOrder(100)] // depois da FollowCamera, que mexe na câmera no LateUpdate
    public class SelectionArrow : MonoBehaviour
    {
        [SerializeField, Tooltip("Folga entre o topo do objeto e a ponta da seta, em metros.")] float gap = 0.12f;
        [SerializeField] float amplitude = 0.06f;
        [SerializeField] float speed = 5f;
        [SerializeField, Tooltip("Texto no canvas do HUD, posicionado acima da seta.")] Text label;
        [SerializeField] float height = 0.15f;

        Transform _target;
        Vector3 _base;

        public Transform Target => _target;
        public bool IsVisible => GetComponent<Renderer>().enabled;

        public Text Label => label;

        /// <summary>Passa a apontar para 'target' com o 'text' em cima; null esconde.</summary>
        public void Point(Transform target, string text)
        {
            GetComponent<Renderer>().enabled = target != null;
            label.enabled = target != null;
            label.text = text;
            if (target == _target) return;
            _target = target;
            if (target == null) return;
            _base = TopOf(target) + Vector3.up * gap;
            Tick(Time.time);
        }

        /// <summary>Centro em x/z e altura do topo das malhas do objeto (sem o halo).</summary>
        static Vector3 TopOf(Transform target)
        {
            var bounds = new Bounds(target.position, Vector3.zero);
            bool first = true;
            foreach (var r in target.GetComponentsInChildren<Renderer>())
            {
                if (r.GetComponent<GlowIgnore>() != null) continue;
                if (first) bounds = r.bounds; else bounds.Encapsulate(r.bounds);
                first = false;
            }
            return new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
        }

        public void Tick(float time)
        {
            if (_target == null) return;
            transform.position = _base + Vector3.up * (amplitude * Mathf.Sin(time * speed));
            var cam = Camera.main;
            if (cam == null) return;
            transform.rotation = cam.transform.rotation;
            // o nome não balança: fica parado logo acima do ponto mais alto da seta
            var top = _base + Vector3.up * amplitude + cam.transform.up * height;
            var tela = cam.WorldToScreenPoint(top);
            label.rectTransform.position = new Vector3(Mathf.Round(tela.x), Mathf.Round(tela.y), 0f);
        }

        void LateUpdate() => Tick(Time.time);
    }
}
