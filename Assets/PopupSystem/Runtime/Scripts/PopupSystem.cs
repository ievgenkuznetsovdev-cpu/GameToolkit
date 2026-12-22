using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IKDev.Core.AddressablesService;
using VContainer;

namespace IKDev.Core.PopupSystem.Runtime
{
    public class PopupSystem
    {
        private readonly CanvasContainer _canvasContainer;
        private readonly IAddressableService _addressableService;
        private readonly List<IPopupView> openPopups;
        private readonly PopupsHolder _popupsHolder;
        
        public event Action<Type> OnShow;
        public event Action<Type> OnHide;
        
        private PopupQueue _popupQueue;
        private IPopupView _currentPopup;
        
        [Inject]
        public PopupSystem(
            CanvasContainer canvasContainer,
            IAddressableService addressableService,
            PopupsHolder popupsHolder)
        {
            _canvasContainer = canvasContainer;
            _addressableService = addressableService;
            _popupsHolder = popupsHolder;
            
            openPopups = new List<IPopupView>();
            _popupQueue = new PopupQueue();
            
        }

        public void SchedulePopup<T>(Type popupType, int priority = 0, Action callback = null)
        {
            
            _popupQueue.SchedulePopup<T>(popupType, callback, priority);
        }
        
        private async UniTask<T> ShowPopup<T>() where T : IPopupView
        {
            
            OnShow?.Invoke(typeof(T));
            
        }

        public void HidePopup<T>()
        {
            OnHide?.Invoke(typeof(T));
        }
        
    }
}