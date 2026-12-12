using Cysharp.Threading.Tasks;
using VContainer;

namespace Core.GameStateMachine.Samples
{
    public class MainState : IState
    {
        [Inject] private TestUI _testUI;
        
        public UniTask EnterState()
        {
            _testUI.SetHeader(nameof(MainState));
            _testUI.EnableButtons(false, true, true);
            return UniTask.CompletedTask;
        }

        public async UniTask ExitState()
        {
            _testUI.DisableButtons();
            _testUI.SetText("Exiting MainState");
            await UniTask.WaitForSeconds(1f);
            _testUI.SetText("");
        }
    }
}