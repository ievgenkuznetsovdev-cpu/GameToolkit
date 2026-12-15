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
        
        public class ProgressReadonly<T> : IProgress<T> where T : struct, IComparable
        {
            public static ProgressReadonly<T> Create(Action<T> callback)
            {
                return new ProgressReadonly<T>(callback);
            }
        
            public event Action<T> ProgressChanged;
            public T Value { get; private set; }

            private readonly bool _reportOnlyChange;

            public ProgressReadonly(Action<T> callback, bool reportOnlyChange = true)
            {
                ProgressChanged += callback;
                _reportOnlyChange = true;
            }
        
            public void Report(T value)
            {
                var oldValue = Value;
                Value = value;

                if (ProgressChanged != null)
                {
                    if (_reportOnlyChange == false || oldValue.CompareTo(value) != 0)
                    {
                        ProgressChanged(value);
                    }
                }
            }
        }
    }
}