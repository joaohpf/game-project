using UnityEngine;

namespace Game.Locations
{
    /// <summary>
    /// Luz ambiente por área: fora da casa fica a do fim de tarde; dentro (térreo ou 2º andar) cai, para as lâmpadas e janelas
    /// darem volume sem escurecer o quintal. Troca suave ao cruzar a porta.
    /// </summary>
    [RequireComponent(typeof(HouseFacadeToggle))]
    public class InteriorAmbient : MonoBehaviour
    {
        [SerializeField] Color outsideSky, outsideEquator, outsideGround;
        [SerializeField] Color insideSky, insideEquator, insideGround;
        [SerializeField] float fadeSeconds = 0.4f;

        HouseFacadeToggle _toggle;
        float _blend;
        bool _started;

        float Wanted
        {
            get
            {
                if (_toggle == null) _toggle = GetComponent<HouseFacadeToggle>();
                return _toggle.IsInside ? 1f : 0f;
            }
        }

        /// <summary>Aplica de uma vez a luz da área atual (começo da cena e testes de render).</summary>
        public void Snap()
        {
            _blend = Wanted;
            Apply();
        }

        void LateUpdate()
        {
            if (!_started) { _started = true; Snap(); return; }
            float wanted = Wanted;
            if (Mathf.Approximately(_blend, wanted)) return;
            _blend = Mathf.MoveTowards(_blend, wanted, Time.deltaTime / Mathf.Max(0.01f, fadeSeconds));
            Apply();
        }

        void Apply()
        {
            RenderSettings.ambientSkyColor = Color.Lerp(outsideSky, insideSky, _blend);
            RenderSettings.ambientEquatorColor = Color.Lerp(outsideEquator, insideEquator, _blend);
            RenderSettings.ambientGroundColor = Color.Lerp(outsideGround, insideGround, _blend);
        }
    }
}
