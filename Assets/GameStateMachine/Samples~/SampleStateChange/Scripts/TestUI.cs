using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Core.GameStateMachine.Samples
{
    public class TestUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _header;
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private TextMeshProUGUI _payloadInput;
        [SerializeField] private Button _testStateButton;
        [SerializeField] private Button _testPayloadButton;
        [SerializeField] private Button _returnButton;
        
        private IStateMachine _stateMachine;

        [Inject]
        private void Construct(IStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
            DisableButtons();
        }
        
        public void SetHeader(string header) => 
            _header.text = header;
        
        public void SetText(string text) =>
            _text.text = text;

        public void OnEnable()
        {
            _testStateButton.onClick.AddListener(HandleTestState);
            _testPayloadButton.onClick.AddListener(HandleTestPayloadState);
            _returnButton.onClick.AddListener(HandleReturnState);
        }

        public void OnDisable()
        {
            _testStateButton.onClick.RemoveListener(HandleTestState);
            _testPayloadButton.onClick.RemoveListener(HandleTestPayloadState);
            _returnButton.onClick.RemoveListener(HandleReturnState);
        }

        private void HandleReturnState()
        {
            _stateMachine.Enter<MainState>();
        }

        private void HandleTestPayloadState()
        {
            _stateMachine.EnterWithPayload<TestStatePayload, TestPayload>(
                new (){Text = _payloadInput.text});
        }

        private void HandleTestState()
        {
            _stateMachine.Enter<TestState>();
        }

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