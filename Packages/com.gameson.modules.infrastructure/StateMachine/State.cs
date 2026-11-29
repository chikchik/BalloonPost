using System;
using System.Collections.Generic;

namespace Gameson
{
    public interface IState
    {
        event Action CompleteEvent;

        void Enter();

        void Exit();

        bool TryExit();

        void AddTransition(IState targetState, Func<bool> condition);

        IState CheckTransition();
    }

    public abstract class State : DisposableBase, IState
    {
        public event Action CompleteEvent;

        private class Transition
        {
            public readonly IState targetState;
            public readonly Func<bool> condition;

            public Transition(IState targetState, Func<bool> condition)
            {
                this.targetState = targetState;
                this.condition = condition;
            }
        }

        private List<Transition> transitions;
        private CompositeDisposable currentDisposable;
        private bool completed;

        protected bool Exiting { get; private set; }

        protected CompositeDisposable CurrentDisposable => currentDisposable ??= new CompositeDisposable();

        public void Enter()
        {
            Completed = false;
            Exiting = false;
            OnEnter();
        }

        public void Exit()
        {
            OnExit();

            currentDisposable?.Dispose();
            currentDisposable = null;
        }

        public bool TryExit()
        {
            if (CanExit)
            {
                Exit();
                return true;
            }

            if (!Exiting)
            {
                Exiting = true;
                OnTryExit();
            }

            return false;
        }

        public bool Completed
        {
            get => completed;
            set
            {
                if (completed != value)
                {
                    completed = value;

                    if (completed)
                        CompleteEvent?.Invoke();
                }
            }
        }

        protected virtual bool CanExit
        {
            get { return true; }
        }

        protected virtual void OnEnter()
        {
        }

        protected virtual void OnExit()
        {
        }

        protected virtual void OnTryExit()
        {
        }

        public void AddTransition(IState targetState, Func<bool> condition)
        {
            transitions ??= new List<Transition>();
            transitions.Add(new Transition(targetState, condition));
        }

        public IState CheckTransition()
        {
            if (transitions != null)
            {
                int count = transitions.Count;
                for (int i = 0; i < count; i++)
                {
                    Transition transition = transitions[i];
                    if (transition.condition())
                        return transition.targetState;
                }
            }
            return null;
        }
    }

    public class DefaultState : State
    {
        public event Action EnterEvent;
        public event Action ExitEvent;

        protected override void OnEnter()
        {
            EnterEvent?.Invoke();
        }

        protected override void OnExit()
        {
            ExitEvent?.Invoke();
        }
    }

    public sealed class NullState : State
    {
    }
}