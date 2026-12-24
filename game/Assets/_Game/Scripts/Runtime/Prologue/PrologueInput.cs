using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Prologue
{
    /// <summary>
    /// Entradas do prólogo criadas em código (InputAction próprios), porque o GameControls.inputactions ainda é o do template
    /// (tarefa pendente da arquitetura). SUPOSIÇÃO provisória: quando o asset ganhar Interact/Examine/Choice1-3, trocar por referências a ele.
    /// </summary>
    public sealed class PrologueInput : IPrologueInput, IDisposable
    {
        readonly InputAction _interact = new InputAction("PrologueInteract", InputActionType.Button, "<Keyboard>/e");
        readonly InputAction _examine = new InputAction("PrologueExamine", InputActionType.Button, "<Keyboard>/f");
        readonly InputAction _advance = new InputAction("PrologueAdvance", InputActionType.Button);
        readonly InputAction _drag = new InputAction("PrologueDrag", InputActionType.Button, "<Mouse>/leftButton");
        readonly InputAction _move = new InputAction("PrologueMove", InputActionType.Value);
        readonly InputAction _delta = new InputAction("PrologueDelta", InputActionType.Value, "<Mouse>/delta");
        readonly InputAction[] _choices = new InputAction[3];

        public PrologueInput()
        {
            _move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            _move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            _advance.AddBinding("<Keyboard>/e");
            _advance.AddBinding("<Keyboard>/enter");
            _advance.AddBinding("<Keyboard>/numpadEnter");
            _advance.AddBinding("<Mouse>/leftButton");
            for (int i = 0; i < 3; i++)
            {
                _choices[i] = new InputAction("PrologueChoice" + (i + 1), InputActionType.Button, "<Keyboard>/" + (i + 1));
                _choices[i].AddBinding("<Keyboard>/numpad" + (i + 1));
            }
        }

        public void Enable()
        {
            _interact.Enable(); _examine.Enable(); _advance.Enable(); _drag.Enable(); _delta.Enable(); _move.Enable();
            foreach (var c in _choices) c.Enable();
        }

        public void Disable()
        {
            _interact.Disable(); _examine.Disable(); _advance.Disable(); _drag.Disable(); _delta.Disable(); _move.Disable();
            foreach (var c in _choices) c.Disable();
        }

        public Vector2 Move => _move.ReadValue<Vector2>();
        public bool InteractPressed => _interact.WasPressedThisFrame();
        public bool InteractHeld => _interact.IsPressed();
        public bool ExaminePressed => _examine.WasPressedThisFrame();
        public bool AdvancePressed => _advance.WasPressedThisFrame();
        public bool AdvanceKeyPressed => _advance.WasPressedThisFrame() && !_drag.WasPressedThisFrame();
        public bool PointerHeld => _drag.IsPressed();
        public Vector2 PointerDelta => _delta.ReadValue<Vector2>();
        public bool ClickPressed => _drag.WasPressedThisFrame();
        public Vector2 PointerPosition => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;

        public int ChoicePressed
        {
            get
            {
                for (int i = 0; i < 3; i++) if (_choices[i].WasPressedThisFrame()) return i + 1;
                return 0;
            }
        }

        public void Dispose()
        {
            Disable();
            _interact.Dispose(); _examine.Dispose(); _advance.Dispose(); _drag.Dispose(); _delta.Dispose(); _move.Dispose();
            foreach (var c in _choices) c.Dispose();
        }
    }
}
