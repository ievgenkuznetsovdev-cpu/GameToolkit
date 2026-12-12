using Cysharp.Threading.Tasks;
using VContainer;

namespace Core.GameStateMachine.Samples
{
    public class TestStatePayload : IPayloadState<TestPayload>
    {
        [Inject] private TestUI _testUI;
        
        public UniTask EnterState(TestPayload payload)
        {
            _testUI.SetText("Entering TestStatePayload");
            _testUI.SetText(payload.Text);
            _testUI.EnableButtons(true, true, false);
            return UniTask.CompletedTask;
        }

        public async UniTask ExitState()
        {
            _testUI.DisableButtons();
            _testUI.SetText("Exiting TestStatePayload");
            await UniTask.WaitForSeconds(1f);
            _testUI.SetText("");
        }
    }
}