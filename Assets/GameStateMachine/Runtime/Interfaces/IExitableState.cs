using Cysharp.Threading.Tasks;

namespace Core.GameStateMachine
{
    public interface IExitableState
    {
        public UniTask ExitState();
    }
}