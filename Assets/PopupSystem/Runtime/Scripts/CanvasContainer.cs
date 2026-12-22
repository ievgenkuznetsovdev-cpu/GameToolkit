using UnityEngine;
using UnityEngine.EventSystems;

namespace IKDev.Core.PopupSystem.Runtime
{
    public class CanvasContainer : MonoBehaviour
    {
        [SerializeField] private Canvas _overlayCanvas;
        [SerializeField] private Canvas _popupCanvas;
        
        [SerializeField] private EventSystem _eventSystem;
        
        public Canvas OverlayCanvas => _overlayCanvas;
        public Canvas PopupCanvas => _popupCanvas;

        public void Awake()
        {
            DontDestroyOnLoad(this);

            DontDestroyOnLoad(_eventSystem.gameObject);
        }
    }
}