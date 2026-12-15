using Cysharp.Threading.Tasks;
using VContainer;

namespace IKDev.Core.GameStateMachine
{
    public interface IStateMachine
    {
        public UniTask Enter<TState>()
            where TState : class, IState;

        public UniTask EnterWithPayload<TState, TPayload>(TPayload payload)
            where TState : class, IPayloadState<TPayload>
            where TPayload : class, IPayload;
    }
}