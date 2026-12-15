using Cysharp.Threading.Tasks;

namespace IKDev.Core.GameStateMachine
{
    public interface IExitableState
    {
        public UniTask ExitState();
    }
}