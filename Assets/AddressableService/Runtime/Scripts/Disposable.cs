using System;

namespace IKDev.Core.AddressablesService
{
    public sealed class Disposable<T> : IDisposable
    {
        private readonly Action<T> _dispose;
        private bool _isDisposed;

        public Disposable(T value, Action<T> onDispose)
        {
            Value = value;
            _dispose = onDispose;
        }
        
        public T Value { get; }
        
        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _dispose(Value);
        }
    }
}