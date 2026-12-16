using ChronoSpark.Core;
using UnityEngine;

namespace ChronoSpark.Player
{
    public sealed class PlayerJumpState : PlayerState
    {
        private bool jumpCut;

        public PlayerJumpState(PlayerController player, StateMachine stateMachine) : base(player, stateMachine) { }
        public override PlayerStateId Id => PlayerStateId.Jump;

        public override void Enter()
        {
            jumpCut = false;
            player.Jump();
        }

        public override void FixedTick(float deltaTime)
        {
            if (player.WantsToClimb())
            {
                stateMachine.ChangeState(player.ClimbState);
                return;
            }

            player.MoveHorizontal(deltaTime);

            // Altura variável: soltar o botão durante a subida encurta o pulo.
            if (!jumpCut && !player.JumpHeld && player.Velocity.y > 0f)
            {
                jumpCut = true;
                player.SetVelocity(new Vector2(player.Velocity.x,
                    player.Velocity.y * player.Stats.jumpCutMultiplier));
            }

            if (player.Velocity.y <= 0f) stateMachine.ChangeState(player.FallState);
        }
    }

    public sealed class PlayerFallState : PlayerState
    {
        public PlayerFallState(PlayerController player, StateMachine stateMachine) : base(player, stateMachine) { }
        public override PlayerStateId Id => PlayerStateId.Fall;

        public override void Enter() =>
            player.SetGravityScale(player.Stats.gravityScale * player.Stats.fallGravityMultiplier);

        public override void Exit() => player.SetGravityScale(player.Stats.gravityScale);

        public override void FixedTick(float deltaTime)
        {
            // Coyote time: ainda dá para pular logo após sair da borda.
            if (player.CanJump)
            {
                stateMachine.ChangeState(player.JumpState);
                return;
            }

            if (player.WantsToClimb())
            {
                stateMachine.ChangeState(player.ClimbState);
                return;
            }

            player.MoveHorizontal(deltaTime);
            player.ClampFallSpeed();

            if (!player.IsGrounded) return;

            player.Land();
            // Com pulo no buffer, o estado de chão pula no próximo passo de física.
            stateMachine.ChangeState(PlayerGroundedState.SelectGroundState(player));
        }
    }
}
