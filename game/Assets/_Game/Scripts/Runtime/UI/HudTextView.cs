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
