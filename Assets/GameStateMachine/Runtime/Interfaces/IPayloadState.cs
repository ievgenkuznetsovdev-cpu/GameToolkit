using Cysharp.Threading.Tasks;

namespace Core.GameStateMachine
{
    public interface IPayloadState<in TPayload> : IExitableState where TPayload : IPayload
    {
        public UniTask EnterState(TPayload payload);
    }
}