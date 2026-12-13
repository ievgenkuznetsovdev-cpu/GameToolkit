namespace Core.GameStateMachine
{
    public interface ILocalStateMachine : IStateMachine
    {
        void AddState(IExitableState state);
        void RemoveState(IExitableState state);
    }
}