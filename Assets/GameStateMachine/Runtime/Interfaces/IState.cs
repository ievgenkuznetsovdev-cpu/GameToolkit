using Cysharp.Threading.Tasks;

namespace Core.GameStateMachine
{
    public interface IState : IExitableState
    {
        public UniTask EnterState();
    }
}