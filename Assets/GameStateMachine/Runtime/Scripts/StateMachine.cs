using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace IKDev.Core.GameStateMachine.Scripts
{
    public class StateMachine : IStateMachine
    {
        private readonly IObjectResolver _resolver;
        
        private IExitableState _activeState;

        public bool IsTransitionInProcess { get; private set; }

        [Inject]
        public StateMachine(IObjectResolver objectResolver)
        {
            _resolver = objectResolver;
        }

        public async UniTask Enter<TState>() 
            where TState : class, IState
        {
            if (IsTransitionInProcess)
                await UniTask.WaitUntil(() => !IsTransitionInProcess);
            
            IsTransitionInProcess = true;
            var state = await ChangeState<TState>() as IState;           
            if (state == null)
            {
                IsTransitionInProcess = false;
                Debug.LogError($"Couldn't change state because {nameof(TState)} is not available!");
                return;
            }
            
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
            if (state == null)
            {
                IsTransitionInProcess = false;
                Debug.LogError($"Couldn't change state because {nameof(TState)} is not available!");
                return;
            }
            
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
        {
            if (_resolver == null)
            {
                Debug.LogError("IObjectResolver is null!");
                return null;
            }

            try
            {
                return _resolver.Resolve<TState>();
            }
            catch (VContainerException e)
            {
                Debug.LogException(e);
                return null;
            }
        }
    }
}