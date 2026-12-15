using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace IKDev.Core.GameStateMachine.Scripts
{
    public class StateMachineLocal : ILocalStateMachine
    {        
        private IExitableState _activeState;
        private readonly Dictionary<Type, IExitableState> _states = new();

        public bool IsTransitionInProcess { get; private set; }
        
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

        public void AddState(IExitableState state)
        {
            if (_states.ContainsKey(state.GetType()))
            {
                Debug.LogWarning($"Trying to add state {nameof(state)} more than once!");
                return;
            }
            _states.Add(state.GetType(), state);
        }

        public void RemoveState(IExitableState state) =>
            _states.Remove(state.GetType());

        private async UniTask<TState> ChangeState<TState>() where TState : class, IExitableState
        {
            var newState = GetState<TState>();
            if (newState == null)
                return null;
            if (_activeState != null)
                await _activeState.ExitState();

            _activeState = newState; 
            return _activeState as TState;
        }

        private IExitableState GetState<TState>() where TState : IExitableState
        {
            if (_states.TryGetValue(typeof(TState), out var state))
                return state;
            
            Debug.LogError($"State {typeof(TState).Name} not registered!");
            return null;
        }

    }
}