using Core.GameStateMachine.Scripts;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Core.GameStateMachine.Samples
{
    public class LocalStateMachinePanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _header;
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private TMP_InputField _payloadInput;
        [SerializeField] private Button _testStateButton;
        [SerializeField] private Button _testPayloadButton;
        [SerializeField] private Button _returnButton;

        private ILocalStateMachine _stateMachine;
        private string _machineName;

        public void Initialize(string machineName)
        {
            _machineName = machineName;

            _stateMachine = new StateMachineLocal();

            var mainState = new LocalMainState(_machineName, this);
            var testState = new LocalTestState(_machineName, this);
            var testStatePayload = new LocalTestStatePayload(_machineName, this);

            _stateMachine.AddState(mainState);
            _stateMachine.AddState(testState);
            _stateMachine.AddState(testStatePayload);

            DisableButtons();

            Debug.Log($"[{_machineName}] State machine created");

            _stateMachine.Enter<LocalMainState>().Forget();
        }

        private void OnEnable()
        {
            _testStateButton.onClick.AddListener(HandleTestState);
            _testPayloadButton.onClick.AddListener(HandleTestPayloadState);
            _returnButton.onClick.AddListener(HandleReturnState);
        }

        private void OnDisable()
        {
            _testStateButton.onClick.RemoveListener(HandleTestState);
            _testPayloadButton.onClick.RemoveListener(HandleTestPayloadState);
            _returnButton.onClick.RemoveListener(HandleReturnState);
        }

        private void OnDestroy()
        {
            Debug.Log($"[{_machineName}] State machine destroyed");
        }

        private void HandleReturnState()
        {
            Debug.Log($"[{_machineName}] Button: Return to MainState");
            _stateMachine.Enter<LocalMainState>().Forget();
        }

        private void HandleTestPayloadState()
        {
            var payloadText = _payloadInput != null ? _payloadInput.text : "";
            Debug.Log($"[{_machineName}] Button: Enter PayloadState with '{payloadText}'");
            _stateMachine.EnterWithPayload<LocalTestStatePayload, LocalTestPayload>(
                new LocalTestPayload { Text = payloadText }).Forget();
        }

        private void HandleTestState()
        {
            Debug.Log($"[{_machineName}] Button: Enter TestState");
            _stateMachine.Enter<LocalTestState>().Forget();
        }

        public void SetHeader(string header) =>
            _header.text = header;

        public void SetText(string text) =>
            _text.text = text;

        public void EnableButtons(bool returnButton, bool testButton, bool testPayloadButton)
        {
            _returnButton.gameObject.SetActive(returnButton);
            _testStateButton.gameObject.SetActive(testButton);
            _testPayloadButton.gameObject.SetActive(testPayloadButton);
        }

        public void DisableButtons()
        {
            _returnButton.gameObject.SetActive(false);
            _testStateButton.gameObject.SetActive(false);
            _testPayloadButton.gameObject.SetActive(false);
        }
    }
}