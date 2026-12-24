using UnityEngine;

namespace Game.Props
{
    /// <summary>Caixa de papelão com duas abas e a fita: as abas fecham e a fita avança de uma ponta à outra.</summary>
    public class TapedBox : MonoBehaviour
    {
        [SerializeField] Transform flapLeft, flapRight;
        [SerializeField] Transform tape; // pivô na ponta de onde a fita sai; escala x de 0 a 1
        [SerializeField] float openAngle = 125f;

        public float Closed { get; private set; }
        public float Taped { get; private set; }

        public void SetClosed(float t)
        {
            Closed = Mathf.Clamp01(t);
            float a = openAngle * (1f - Closed);
            flapLeft.localRotation = Quaternion.Euler(0f, 0f, a);
            flapRight.localRotation = Quaternion.Euler(0f, 0f, -a);
        }

        public void SetTaped(float t)
        {
            Taped = Mathf.Clamp01(t);
            tape.gameObject.SetActive(Taped > 0f);
            tape.localScale = new Vector3(Mathf.Max(Taped, 0.001f), 1f, 1f);
        }
    }
}
