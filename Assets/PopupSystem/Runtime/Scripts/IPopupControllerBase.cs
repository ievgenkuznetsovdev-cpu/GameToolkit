using Cysharp.Threading.Tasks;

namespace IKDev.Core.PopupSystem.Runtime
{
    public interface IPopupControllerBase
    {
        UniTask Schedule();
        void Hide();
    }
}