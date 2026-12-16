using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ChronoSpark.Core
{
    /// <summary>Único ponto do jogo que conhece o Input System.</summary>
    [CreateAssetMenu(fileName = "InputReader", menuName = "Chrono Spark/Input Reader")]
    public class InputReader : ScriptableObject
    {
        [SerializeField] private InputActionAsset actions;

        private InputActionMap playerMap;
        private InputAction moveAction;
        private InputAction jumpAction;
        private InputAction sprintAction;
        private InputAction pauseAction;

        public event Action JumpPressed;
        public event Action PausePressed;

        public Vector2 Move => moveAction?.ReadValue<Vector2>() ?? Vector2.zero;
        public bool JumpHeld => jumpAction != null && jumpAction.IsPressed();
        public bool SprintHeld => sprintAction != null && sprintAction.IsPressed();

        public void Enable()
        {
            Disable();

            playerMap = actions.FindActionMap("Player", true);
            moveAction = playerMap.FindAction("Move", true);
            jumpAction = playerMap.FindAction("Jump", true);
            sprintAction = playerMap.FindAction("Sprint", true);
            pauseAction = playerMap.FindAction("Pause", true);

            jumpAction.performed += HandleJump;
            pauseAction.performed += HandlePause;
            playerMap.Enable();
        }

        public void Disable()
        {
            if (playerMap == null) return;

            jumpAction.performed -= HandleJump;
            pauseAction.performed -= HandlePause;
            playerMap.Disable();
            playerMap = null;
        }

        private void HandleJump(InputAction.CallbackContext context) => JumpPressed?.Invoke();
        private void HandlePause(InputAction.CallbackContext context) => PausePressed?.Invoke();
    }
}
