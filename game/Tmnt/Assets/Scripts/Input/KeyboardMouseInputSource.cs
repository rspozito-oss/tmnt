using Tmnt.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tmnt.Input
{
    /// <summary>
    /// Fonte de comandos por teclado e mouse.
    /// Teclado (WASD ou setas) navega; botões do mouse atacam.
    /// </summary>
    public sealed class KeyboardMouseInputSource : MonoBehaviour, IPlayerInputSource
    {
        private InputAction _move;
        private InputAction _pointer;
        private InputAction _primaryAttack;
        private InputAction _secondaryAttack;

        private void Awake()
        {
            _move = new InputAction("Move", InputActionType.Value);
            _move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            _pointer = new InputAction("Pointer", InputActionType.Value, "<Mouse>/position");
            _primaryAttack = new InputAction("PrimaryAttack", InputActionType.Button, "<Mouse>/leftButton");
            _secondaryAttack = new InputAction("SecondaryAttack", InputActionType.Button, "<Mouse>/rightButton");
        }

        private void OnEnable()
        {
            _move.Enable();
            _pointer.Enable();
            _primaryAttack.Enable();
            _secondaryAttack.Enable();
        }

        private void OnDisable()
        {
            _move.Disable();
            _pointer.Disable();
            _primaryAttack.Disable();
            _secondaryAttack.Disable();
        }

        private void OnDestroy()
        {
            _move.Dispose();
            _pointer.Dispose();
            _primaryAttack.Dispose();
            _secondaryAttack.Dispose();
        }

        public PlayerCommands Read()
        {
            return new PlayerCommands
            {
                Move = Vector2.ClampMagnitude(_move.ReadValue<Vector2>(), 1f),
                PointerScreenPosition = _pointer.ReadValue<Vector2>(),
                PrimaryAttackPressed = _primaryAttack.WasPressedThisFrame(),
                SecondaryAttackPressed = _secondaryAttack.WasPressedThisFrame()
            };
        }
    }
}
