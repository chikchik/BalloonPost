namespace Gameson
{
    public sealed class StateMachine : DisposableBase
    {
        private IState currentState;
        private IState nextState;

        public void GoTo(IState state, bool instant = false)
        {
            if (currentState != null)
            {
                if (instant)
                {
                    currentState.Exit();
                }
                else if (!currentState.TryExit())
                {
                    currentState.CompleteEvent += OnCurrentStateCompleteEvent;
                    nextState = state;
                    return;
                }
            }

            currentState = state;

            currentState?.Enter();
        }

        public void CheckTransitions()
        {
            if (currentState == null)
                return;

            IState targetState = currentState.CheckTransition();
            if (targetState != null)
                GoTo(targetState);
        }

        protected override void OnDispose()
        {
            GoTo(null, true);

            base.OnDispose();
        }

        private void OnCurrentStateCompleteEvent()
        {
            if (currentState != null)
                currentState.CompleteEvent -= OnCurrentStateCompleteEvent;

            GoTo(nextState, true);
        }
    }
}