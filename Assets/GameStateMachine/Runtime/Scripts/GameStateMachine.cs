using Cysharp.Threading.Tasks;
using VContainer;

namespace Core.GameStateMachine.Scripts
{
    public class GameStateMachine : IStateMachine
    {
        private IExitableState _activeState;
        private IObjectResolver _resolver;

        public bool IsTransitionInProcess { get; private set; }

        [Inject]
        public GameStateMachine(IObjectResolver objectResolver)
        {
            _resolver = objectResolver;
        }

        public void SetResolver(IObjectResolver resolver)
        {
            _resolver = resolver;
        }
        
        public async UniTask Enter<TState>() 
            where TState : class, IState
        {
            if (IsTransitionInProcess)
                await UniTask.WaitUntil(() => !IsTransitionInProcess);
            
            IsTransitionInProcess = true;
            var state = await ChangeState<TState>() as IState;
            await state.EnterState();
            IsTransitionInProcess = false;
        }

        public async UniTask EnterWithPayload<TState, TPayload>(TPayload payload)
            where TState : class, IPayloadState<TPayload> 
            where TPayload : class, IPayload
        {
            if (IsTransitionInProcess)
                await UniTask.WaitUntil(() => !IsTransitionInProcess);
            
            IsTransitionInProcess = true;
            var state = await ChangeState<TState>() as IPayloadState<TPayload>;
            await state.EnterState(payload);
            IsTransitionInProcess = false;
        }

        private async UniTask<TState> ChangeState<TState>() where TState : class, IExitableState
        {
            if (_activeState != null)
                await _activeState.ExitState();
            
            _activeState = GetState<TState>();
            return _activeState as TState;
        }
        
        private IExitableState GetState<TState>() where TState : IExitableState 
            => _resolver.Resolve<TState>();
    }
}