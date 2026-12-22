using System;
using System.Collections.Generic;

namespace IKDev.Core.PopupSystem.Runtime
{
    public class PopupQueue
    {
        private Queue<OpenPopupTask> _queue = new Queue<OpenPopupTask>();

        public void SchedulePopup<T>(Type popupType, Action callback, int priority = 0)
        {
            var newRequest = new OpenPopupTask(popupType, priority, callback);
        }
    }
}