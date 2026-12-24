using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Textos fixos da tela: dica de controle discreta embaixo ("[W A S D] Andar"), aviso de interação que só aparece perto do objeto
    /// ("[E] Abrir a geladeira") e o objetivo no canto superior esquerdo.
    /// </summary>
    public class HudTextView : MonoBehaviour
    {
        [SerializeField] Text hint;
        [SerializeField] Text prompt;
        [SerializeField] Text objective;
        [SerializeField] GameObject progress;          // barra do "[E, segurar]"
        [SerializeField] RectTransform progressFill;

        public bool ProgressVisible => progress != null && progress.activeSelf;
        public float ProgressValue => progressFill != null ? progressFill.anchorMax.x : 0f;

        /// <summary>Texto de missão do roteiro, com contador quando houver (ex.: "MISSÃO: pintar o quarto (0/3 paredes)").</summary>
        public static string Mission(string text, int done = 0, int total = 0, string unit = "")
        {
            if (string.IsNullOrEmpty(text)) return "";
            // é pedido todo quadro: montado uma vez só (a unidade é sempre a mesma para cada missão)
            if (!_missions.TryGetValue(text, out var counts)) _missions[text] = counts = new System.Collections.Generic.Dictionary<int, string>();
            int key = total * 1000 + done;
            if (!counts.TryGetValue(key, out var mission))
                counts[key] = mission = "MISSÃO: " + text + (total > 0 ? $" ({done}/{total} {unit})" : "");
            return mission;
        }

        static readonly System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<int, string>> _missions =
            new System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<int, string>>();

        /// <summary>0 a 1; menor que zero esconde a barra.</summary>
        public void SetProgress(float value)
        {
            if (progress == null) return;
            progress.SetActive(value >= 0f);
            progressFill.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
        }

        public string HintText => hint.text;
        public bool HintVisible => hint.gameObject.activeSelf;
        public string PromptText => prompt.text;
        public bool PromptVisible => prompt.gameObject.activeSelf;
        public string ObjectiveText => objective.text;
        public bool ObjectiveVisible => objective.gameObject.activeSelf;

        public void SetHint(string text)
        {
            hint.text = text ?? "";
            hint.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        public void SetPrompt(string text)
        {
            prompt.text = text ?? "";
            prompt.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        public void SetObjective(string text)
        {
            objective.text = text ?? "";
            objective.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }
    }
}
