using ChronoSpark.Core;
using UnityEngine;

namespace ChronoSpark.Enemies
{
    internal abstract class DroneState : IState
    {
        protected readonly DroneEnemy drone;
        protected readonly StateMachine stateMachine;

        protected DroneState(DroneEnemy drone, StateMachine stateMachine)
        {
            this.drone = drone;
            this.stateMachine = stateMachine;
        }

        public virtual void Enter() { }
        public virtual void FixedTick(float deltaTime) { }
        public virtual void Exit() { }
    }

    internal sealed class DronePatrolState : DroneState
    {
        private bool headingToB = true;

        public DronePatrolState(DroneEnemy drone, StateMachine stateMachine) : base(drone, stateMachine) { }

        public override void FixedTick(float deltaTime)
        {
            if (drone.DetectsPlayer)
            {
                stateMachine.ChangeState(drone.ChaseState);
                return;
            }

            Vector2 destination = headingToB ? drone.WorldB : drone.WorldA;
            if (drone.MoveTowards(destination, drone.PatrolSpeed, deltaTime)) headingToB = !headingToB;
        }
    }

    internal sealed class DroneChaseState : DroneState
    {
        public DroneChaseState(DroneEnemy drone, StateMachine stateMachine) : base(drone, stateMachine) { }

        public override void FixedTick(float deltaTime)
        {
            if (!drone.DetectsPlayer)
            {
                stateMachine.ChangeState(drone.PatrolState);
                return;
            }

            if (drone.PlayerInAttackRange)
            {
                stateMachine.ChangeState(drone.AttackState);
                return;
            }

            drone.MoveTowards(drone.PlayerOnPath, drone.ChaseSpeed, deltaTime);
        }
    }

    /// <summary>Aviso, investida até onde o jogador estava e pausa.</summary>
    internal sealed class DroneAttackState : DroneState
    {
        private float timer;
        private bool lunging;
        private Vector2 target;

        public DroneAttackState(DroneEnemy drone, StateMachine stateMachine) : base(drone, stateMachine) { }

        public override void Enter()
        {
            timer = 0f;
            lunging = false;
            drone.SetWarning(true);
        }

        public override void Exit() => drone.SetWarning(false);

        public override void FixedTick(float deltaTime)
        {
            timer += deltaTime;
            if (timer < drone.AttackWindup) return;

            if (!lunging)
            {
                lunging = true;
                target = drone.PlayerOnPath;
                drone.SetWarning(false);
            }

            if (timer < drone.AttackWindup + drone.LungeDuration)
                drone.MoveTowards(target, drone.LungeSpeed, deltaTime);
            else if (timer >= drone.AttackWindup + drone.LungeDuration + drone.AttackCooldown)
                stateMachine.ChangeState(drone.ChaseState);
        }
    }
}
