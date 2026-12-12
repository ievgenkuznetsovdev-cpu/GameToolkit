using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Core.GameStateMachine.Samples
{
    public class Bootstrap : MonoBehaviour
    {
        [Inject] private IStateMachine _stateMachine;

        public void Awake()
        {
            InitializeAsync().Forget();
        }

        private async UniTaskVoid InitializeAsync()
        {
            await UniTask.Yield();
            _stateMachine.Enter<MainState>();
        }
    }
}