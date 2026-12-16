namespace ChronoSpark.Core
{
    public interface IState
    {
        void Enter();
        void FixedTick(float deltaTime);
        void Exit();
    }
}
