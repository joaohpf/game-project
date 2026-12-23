using UnityEngine;

namespace Game.Characters
{
    /// <summary>
    /// Billboard no eixo Y (como o Sprite3D do Godot em modo Y-billboard): fica em pé, sem inclinar,
    /// sempre virado para a câmera (só gira em torno de Y).
    /// </summary>
    [ExecuteAlways]
    public class YBillboard : MonoBehaviour
    {
        void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null) return;
            transform.rotation = Quaternion.Euler(0f, cam.transform.eulerAngles.y, 0f);
        }
    }
}
