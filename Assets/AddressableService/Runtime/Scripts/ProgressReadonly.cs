using System;

namespace IKDev.Core.AddressablesService
{
    public class ProgressReadonly<T> : IProgress<T> where T : struct, IComparable
    {
        public event Action<T> OnProgressChanged;
        public T Value { get; private set; }

        private readonly bool _reportOnlyChange;

        public static ProgressReadonly<T> Create(Action<T> callback) =>
            new ProgressReadonly<T>(callback);
        
        public ProgressReadonly(Action<T> callback, bool reportOnlyChange = true)
        {
            OnProgressChanged += callback;
            _reportOnlyChange = true;
        }
        
        public void Report(T value)
        {
            var oldValue = Value;
            Value = value;

            if (OnProgressChanged != null)
            {
                if (_reportOnlyChange == false || oldValue.CompareTo(value) != 0)
                {
                    OnProgressChanged(value);
                }
            }
        }
    }
}