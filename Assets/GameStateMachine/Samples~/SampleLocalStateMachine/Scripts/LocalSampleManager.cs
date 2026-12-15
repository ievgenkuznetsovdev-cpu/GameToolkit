using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Core.GameStateMachine.Samples
{
    public class LocalSampleManager : MonoBehaviour
    {
        [SerializeField] private Button _createButton;
        [SerializeField] private Button _removeButton;
        [SerializeField] private Transform _container;
        [SerializeField] private LocalStateMachinePanel _panelPrefab;

        private const int MaxInstances = 3;
        private readonly List<LocalStateMachinePanel> _instances = new();
        private int _createdCount;

        private void OnEnable()
        {
            _createButton.onClick.AddListener(HandleCreate);
            _removeButton.onClick.AddListener(HandleRemove);
        }

        private void OnDisable()
        {
            _createButton.onClick.RemoveListener(HandleCreate);
            _removeButton.onClick.RemoveListener(HandleRemove);
        }

        private void Start()
        {
            UpdateButtonStates();
        }

        private void HandleCreate()
        {
            if (_instances.Count >= MaxInstances)
                return;

            _createdCount++;
            var machineName = $"SM-{_createdCount}";

            var panel = Instantiate(_panelPrefab, _container);
            panel.Initialize(machineName);
            _instances.Add(panel);

            Debug.Log($"Created state machine '{machineName}' ({_instances.Count}/{MaxInstances})");
            UpdateButtonStates();
        }

        private void HandleRemove()
        {
            if (_instances.Count == 0)
                return;

            var last = _instances[_instances.Count - 1];
            _instances.RemoveAt(_instances.Count - 1);

            Debug.Log($"Removed state machine ({_instances.Count}/{MaxInstances})");
            Destroy(last.gameObject);

            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            _createButton.interactable = _instances.Count < MaxInstances;
            _removeButton.interactable = _instances.Count > 0;
        }
    }
}