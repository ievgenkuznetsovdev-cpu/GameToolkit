using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.GameStateMachine.Samples
{
    public class LocalTestStatePayload : IPayloadState<LocalTestPayload>
    {
        private readonly string _machineName;
        private readonly LocalStateMachinePanel _panel;

        public LocalTestStatePayload(string machineName, LocalStateMachinePanel panel)
        {
            _machineName = machineName;
            _panel = panel;
        }

        public UniTask EnterState(LocalTestPayload payload)
        {
            Debug.Log($"[{_machineName}] Entering {nameof(LocalTestStatePayload)} with payload: {payload.Text}");
            _panel.SetHeader($"{_machineName}: {nameof(LocalTestStatePayload)}");
            _panel.SetText(payload.Text);
            _panel.EnableButtons(true, true, false);
            return UniTask.CompletedTask;
        }

        public async UniTask ExitState()
        {
            Debug.Log($"[{_machineName}] Exiting {nameof(LocalTestStatePayload)}");
            _panel.DisableButtons();
            _panel.SetText($"Exiting {nameof(LocalTestStatePayload)}");
            await UniTask.WaitForSeconds(1f);
            _panel.SetText("");
        }
    }
}