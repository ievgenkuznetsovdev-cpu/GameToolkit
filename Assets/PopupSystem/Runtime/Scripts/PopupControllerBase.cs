using Cysharp.Threading.Tasks;

namespace IKDev.Core.PopupSystem.Runtime
{
    public abstract class PopupControllerBase<T> : IPopupControllerBase where T : IPopupView 
    {
        protected T View;

        public abstract UniTask Schedule();
        public abstract void Hide();
    }
}