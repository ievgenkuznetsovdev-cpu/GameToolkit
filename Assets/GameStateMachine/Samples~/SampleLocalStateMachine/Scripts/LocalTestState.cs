using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.GameStateMachine.Samples
{
    public class LocalTestState : IState
    {
        private readonly string _machineName;
        private readonly LocalStateMachinePanel _panel;

        public LocalTestState(string machineName, LocalStateMachinePanel panel)
        {
            _machineName = machineName;
            _panel = panel;
        }

        public UniTask EnterState()
        {
            Debug.Log($"[{_machineName}] Entering {nameof(LocalTestState)}");
            _panel.SetHeader($"{_machineName}: {nameof(LocalTestState)}");
            _panel.EnableButtons(true, false, true);
            return UniTask.CompletedTask;
        }

        public async UniTask ExitState()
        {
            Debug.Log($"[{_machineName}] Exiting {nameof(LocalTestState)}");
            _panel.DisableButtons();
            _panel.SetText($"Exiting {nameof(LocalTestState)}");
            await UniTask.WaitForSeconds(1f);
            _panel.SetText("");
        }
    }
}