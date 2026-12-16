using ChronoSpark.Core;
using ChronoSpark.Interactables;
using UnityEngine;

namespace ChronoSpark.Player
{
    public sealed class PlayerClimbState : PlayerState
    {
        private Ladder ladder;

        public PlayerClimbState(PlayerController player, StateMachine stateMachine) : base(player, stateMachine) { }
        public override PlayerStateId Id => PlayerStateId.Climb;

        public override void Enter()
        {
            ladder = player.CurrentLadder;
            player.SetGravityScale(0f);
            player.SetVelocity(Vector2.zero);
            player.SetPassThroughGround(true);
        }

        public override void Exit()
        {
            player.SetGravityScale(player.Stats.gravityScale);
            player.SetPassThroughGround(false);
        }

        public override void FixedTick(float deltaTime)
        {
            // Pular cancela a escalada.
            if (player.HasBufferedJump)
            {
                player.StartLadderRegrabDelay();
                stateMachine.ChangeState(player.JumpState);
                return;
            }

            if (player.CurrentLadder == null)
            {
                stateMachine.ChangeState(player.FallState);
                return;
            }

            float vertical = player.MoveInput.y;

            // Chegou ao topo ou à base: encaixa os pés no nível do piso e sai.
            if (vertical > 0f && player.FeetY >= ladder.TopY)
            {
                LeaveAt(ladder.TopY, player.IdleState);
                return;
            }

            if (vertical < 0f && player.FeetY <= ladder.BottomY)
            {
                LeaveAt(ladder.BottomY, player.FallState);
                return;
            }

            float offsetX = ladder.CenterX - player.transform.position.x;
            float snapSpeed = Mathf.Clamp(offsetX / deltaTime,
                -player.Stats.ladderSnapSpeed, player.Stats.ladderSnapSpeed);

            player.SetVelocity(new Vector2(snapSpeed, vertical * player.Stats.climbSpeed));
        }

        private void LeaveAt(float feetY, PlayerState next)
        {
            player.SetVelocity(Vector2.zero);
            player.MoveFeetTo(feetY);
            stateMachine.ChangeState(next);
        }
    }
}
