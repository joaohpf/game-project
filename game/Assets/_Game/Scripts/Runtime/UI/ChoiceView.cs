using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Opções de escolha na tela (1 a 3). Teclas 1/2/3 chegam pelo PrologueDialoguePresenter (Pick); o clique é lido aqui
    /// mesmo (sem EventSystem): passar o mouse destaca a linha e clicar escolhe.
    /// </summary>
    public class ChoiceView : MonoBehaviour
    {
        [SerializeField] GameObject root;
        [SerializeField] Text[] labels;
        [SerializeField] Image[] backgrounds;
        [SerializeField] Color normal = new Color(0.06f, 0.06f, 0.07f, 0.92f);
        [SerializeField] Color hover = new Color(0.32f, 0.22f, 0.12f, 0.96f);

        int _count;

        public bool Visible => root != null && root.activeSelf;
        public int OptionCount => _count;
        public int Picked { get; private set; } = -1;
        public string LabelAt(int i) => labels[i].text;

        public void Show(string[] options)
        {
            _count = Mathf.Min(options.Length, labels.Length);
            Picked = -1;
            for (int i = 0; i < labels.Length; i++)
            {
                bool on = i < _count;
                labels[i].transform.parent.gameObject.SetActive(on);
                if (on) labels[i].text = (i + 1) + ".  " + options[i];
            }
            root.SetActive(true);
        }

        public void Hide() => root.SetActive(false);

        /// <summary>Escolhe a opção (0 a 2). Ignora índice fora do que está na tela.</summary>
        public bool Pick(int index)
        {
            if (!Visible || index < 0 || index >= _count || Picked >= 0) return false;
            Picked = index;
            return true;
        }

        void Update()
        {
            if (!Visible || Mouse.current == null) return;
            Vector2 p = Mouse.current.position.ReadValue();
            for (int i = 0; i < _count; i++)
            {
                var rt = (RectTransform)backgrounds[i].transform;
                bool over = RectTransformUtility.RectangleContainsScreenPoint(rt, p, null);
                backgrounds[i].color = over ? hover : normal;
                if (over && Mouse.current.leftButton.wasPressedThisFrame) Pick(i);
            }
        }
    }
}
