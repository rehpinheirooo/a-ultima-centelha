using UnityEngine;

namespace ChronoSpark.Player
{
    /// <summary>Traduz o estado da FSM para os parâmetros do Animator.</summary>
    [RequireComponent(typeof(PlayerController), typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int IsClimbing = Animator.StringToHash("IsClimbing");
        private static readonly int VerticalVelocity = Animator.StringToHash("VerticalVelocity");
        private static readonly int Hurt = Animator.StringToHash("Hurt");

        private PlayerController controller;
        private Animator animator;

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            animator = GetComponent<Animator>();
        }

        private void Update()
        {
            PlayerStateId state = controller.CurrentStateId;
            bool moving = state == PlayerStateId.Run || state == PlayerStateId.Sprint;

            // Pela FSM, e não pela velocidade, para não "correr" parado numa plataforma móvel.
            animator.SetFloat(Speed, moving ? Mathf.Abs(controller.Velocity.x) : 0f);
            animator.SetBool(IsGrounded, controller.IsGrounded);
            animator.SetBool(IsClimbing, state == PlayerStateId.Climb);
            animator.SetFloat(VerticalVelocity, controller.Velocity.y);
            animator.SetBool(Hurt, state == PlayerStateId.Hurt || state == PlayerStateId.Dead);
        }
    }
}
