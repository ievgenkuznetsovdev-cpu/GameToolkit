using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.GameStateMachine.Samples
{
    public class LocalMainState : IState
    {
        private readonly string _machineName;
        private readonly LocalStateMachinePanel _panel;

        public LocalMainState(string machineName, LocalStateMachinePanel panel)
        {
            _machineName = machineName;
            _panel = panel;
        }

        public UniTask EnterState()
        {
            Debug.Log($"[{_machineName}] Entering {nameof(LocalMainState)}");
            _panel.SetHeader($"{_machineName}: {nameof(LocalMainState)}");
            _panel.EnableButtons(false, true, true);
            return UniTask.CompletedTask;
        }

        public async UniTask ExitState()
        {
            Debug.Log($"[{_machineName}] Exiting {nameof(LocalMainState)}");
            _panel.DisableButtons();
            _panel.SetText($"Exiting {nameof(LocalMainState)}");
            await UniTask.WaitForSeconds(1f);
            _panel.SetText("");
        }
    }
}