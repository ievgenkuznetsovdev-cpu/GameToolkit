using Cysharp.Threading.Tasks;

namespace IKDev.Core.GameStateMachine
{
    public interface IState : IExitableState
    {
        public UniTask EnterState();
    }
}