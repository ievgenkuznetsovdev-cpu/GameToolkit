using Cysharp.Threading.Tasks;
using VContainer;

namespace Core.GameStateMachine.Samples
{
    public class TestState : IState
    {
        [Inject] private TestUI _testUI;
        
        public UniTask EnterState()
        {
            _testUI.SetHeader(nameof(TestState));
            _testUI.EnableButtons(true, false, true);
            return UniTask.CompletedTask;
        }

        public async UniTask ExitState()
        {
            _testUI.DisableButtons();
            _testUI.SetText("Exiting TestState");
            await UniTask.WaitForSeconds(1f);
            _testUI.SetText("");
        }
    }
}