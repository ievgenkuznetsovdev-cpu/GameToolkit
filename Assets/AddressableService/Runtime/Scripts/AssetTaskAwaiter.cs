using System;
using System.Runtime.CompilerServices;

namespace IKDev.Core.AddressablesService
{
    public sealed class AssetTaskAwaiter : INotifyCompletion
    {
        public bool IsCompleted { get; private set; }

        private readonly AssetTaskBase _taskBase;
        private Action _continuation;

        public AssetTaskAwaiter(AssetTaskBase taskBase)
        {
            IsCompleted = false;
            _taskBase = taskBase;

            _taskBase.OnComplete += () =>
            {
                IsCompleted = true;
                _continuation?.Invoke();
            };
        }

        public void GetResult()
        {
            if (_taskBase.Exception != null)
            {
                throw new InvalidOperationException($"Asset task loading error: {_taskBase.Exception.Message}",
                    _taskBase.Exception);
            }
        }

        public void OnCompleted(Action continuation)
        {
            _continuation = continuation;
        }
    }
}