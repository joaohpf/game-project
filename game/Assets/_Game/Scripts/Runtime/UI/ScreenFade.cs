using UnityEngine;

namespace Game.UI
{
    /// <summary>Tela preta: escurece e clareia (comandos Yarn "escurecer" e "clarear").</summary>
    public class ScreenFade : MonoBehaviour
    {
        public const float Seconds = 1.2f;

        [SerializeField] CanvasGroup black;

        float _goal;

        public float Alpha => black.alpha;
        public bool IsFading => !Mathf.Approximately(black.alpha, _goal);

        public void FadeTo(float alpha) => _goal = Mathf.Clamp01(alpha);

        public void Step(float dt) => black.alpha = Mathf.MoveTowards(black.alpha, _goal, dt / Seconds);

        void Update() => Step(Time.unscaledDeltaTime);
    }
}
