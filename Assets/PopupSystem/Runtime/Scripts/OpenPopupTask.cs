using System;
using UnityEngine;

namespace IKDev.Core.PopupSystem.Runtime
{
    public class OpenPopupTask : IDisposable
    {
        public Type PopupType { get; private set; }
        public int Priority { get; private set; }
        public Action OnOpen { get; private set; }

        public OpenPopupTask(Type popupType, int priority = 0, Action onOpen = null)
        {
            if (popupType is IPopupView)
            {
                PopupType = popupType;
                Priority = priority;
                OnOpen = onOpen;
                return;
            }
            
            Debug.LogError($"Cannot open popup view of type {popupType.ToString()}");
            Dispose();
        }

        public void Dispose()
        {
        }
    }
}