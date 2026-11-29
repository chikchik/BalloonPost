namespace Gameson
{
    public class DisposableToken<TObservableDisposable> where TObservableDisposable : class, IObservableDisposable
    {
        private TObservableDisposable value;

        public TObservableDisposable Value
        {
            get => value;
            set
            {
                DisposeValue();

                this.value = value;
                if (this.value != null)
                {
                    this.value.Disposed += k => { this.value = null; };
                }
            }
        }

        public void DisposeValue()
        {
            value?.Dispose();
        }
    }

    public class DisposableToken : DisposableToken<IObservableDisposable>
    {
    }
}