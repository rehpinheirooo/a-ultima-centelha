using System;

namespace ChronoSpark.Core
{
    /// <summary>FSM genérica, reutilizada pelo Player e (futuramente) pelos inimigos.</summary>
    public class StateMachine
    {
        public IState Current { get; private set; }

        public event Action<IState, IState> OnStateChanged;

        public void ChangeState(IState next)
        {
            if (next == null || next == Current) return;

            IState previous = Current;
            previous?.Exit();
            Current = next;
            Current.Enter();
            OnStateChanged?.Invoke(previous, next);
        }

        public void FixedTick(float deltaTime) => Current?.FixedTick(deltaTime);
    }
}
