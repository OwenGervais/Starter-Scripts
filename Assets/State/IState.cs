namespace Patterns.Behavioral.State
{
    public interface IState
    {
        void Enter();
        void Tick();
        void Exit();
    }
}