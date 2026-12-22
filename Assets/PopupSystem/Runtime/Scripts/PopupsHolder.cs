using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace IKDev.Core.PopupSystem.Runtime
{
    [CreateAssetMenu(fileName = "PopupsHolder", menuName = "IKDev/PopupSystem/PopupsHolder", order = 1)]
    public class PopupsHolder : ScriptableObject
    {
        [SerializeField] private List<AssetReference> _popups = new();

        [SerializeField] private List<string> _popupTypeKeys = new();
        [SerializeField] private List<AssetReference> _popupTypeValues = new();

        private Dictionary<Type, AssetReference> _popupsDictionary;

        public AssetReference GetPopup(Type popupType)
        {
            EnsureDictionary();

            if (_popupsDictionary.TryGetValue(popupType, out AssetReference popup))
                return popup;

            Debug.LogError($"Couldn't find popup of type {popupType}");
            return null;
        }

        private void EnsureDictionary()
        {
            if (_popupsDictionary != null)
                return;

            _popupsDictionary = new Dictionary<Type, AssetReference>();
            for (int i = 0; i < _popupTypeKeys.Count; i++)
            {
                var type = Type.GetType(_popupTypeKeys[i]);
                if (type != null)
                    _popupsDictionary[type] = _popupTypeValues[i];
                else
                    Debug.LogError($"PopupsHolder: Could not resolve type '{_popupTypeKeys[i]}'.");
            }
        }

        public void PopulateDictionary()
        {
            _popupTypeKeys.Clear();
            _popupTypeValues.Clear();
            _popupsDictionary = null;

#if UNITY_EDITOR
            foreach (var popup in _popups)
            {
                if (popup == null || popup.editorAsset == null)
                    continue;

                var go = popup.editorAsset as GameObject;
                if (go == null)
                    continue;

                var view = go.GetComponent<IPopupView>();
                if (view == null)
                {
                    Debug.LogWarning($"Popup prefab '{go.name}' does not have a component implementing IPopupView.");
                    continue;
                }

                var typeName = view.GetType().AssemblyQualifiedName;
                if (_popupTypeKeys.Contains(typeName))
                {
                    Debug.LogWarning($"Duplicate popup type '{view.GetType().Name}' found on prefab '{go.name}'. Skipping.");
                    continue;
                }

                _popupTypeKeys.Add(typeName);
                _popupTypeValues.Add(popup);
            }

            Debug.Log($"PopupsHolder: Populated {_popupTypeKeys.Count} popup(s).");
#else
            Debug.LogError("PopulateDictionary can only be called in the Editor.");
#endif
        }
    }
}