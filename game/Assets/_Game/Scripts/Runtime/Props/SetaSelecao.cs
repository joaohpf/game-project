using UnityEngine;

namespace Game.Props
{
    /// <summary>Setinha que flutua sobre o objeto selecionado, sobe e desce de leve e fica virada para a câmera.</summary>
    [DefaultExecutionOrder(100)] // depois da FollowCamera, que mexe na câmera no LateUpdate
    public class SetaSelecao : MonoBehaviour
    {
        [SerializeField, Tooltip("Folga entre o topo do objeto e a ponta da seta, em metros.")] float folga = 0.12f;
        [SerializeField] float amplitude = 0.025f;
        [SerializeField] float velocidade = 4f;

        Transform _alvo;
        Vector3 _base;

        public Transform Alvo => _alvo;
        public bool Visivel => GetComponent<Renderer>().enabled;

        /// <summary>Passa a apontar para 'alvo'; null esconde.</summary>
        public void Apontar(Transform alvo)
        {
            GetComponent<Renderer>().enabled = alvo != null;
            if (alvo == _alvo) return;
            _alvo = alvo;
            if (alvo == null) return;
            _base = TopoDe(alvo) + Vector3.up * folga;
            Tick(Time.time);
        }

        /// <summary>Centro em x/z e altura do topo das malhas do objeto (sem o halo).</summary>
        static Vector3 TopoDe(Transform alvo)
        {
            var limites = new Bounds(alvo.position, Vector3.zero);
            bool primeiro = true;
            foreach (var r in alvo.GetComponentsInChildren<Renderer>())
            {
                if (r.GetComponent<GlowIgnore>() != null) continue;
                if (primeiro) limites = r.bounds; else limites.Encapsulate(r.bounds);
                primeiro = false;
            }
            return new Vector3(limites.center.x, limites.max.y, limites.center.z);
        }

        public void Tick(float time)
        {
            if (_alvo == null) return;
            transform.position = _base + Vector3.up * (amplitude * Mathf.Sin(time * velocidade));
            var cam = Camera.main;
            if (cam != null) transform.rotation = cam.transform.rotation;
        }

        void LateUpdate() => Tick(Time.time);
    }
}
