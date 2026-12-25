using System;

namespace LOGIYGames.Abilities
{
    public enum AbilityEndReason
    {
        Completed,
        Canceled,
        Interrupted,
        Failed
    }

    public sealed class AbilityStateMachine
    {
        private AbilityState _currentState;
        private int _transitionVersion;

        public event Action<AbilityEndReason> Ended;

        public AbilityState CurrentState => _currentState;
        public bool IsRunning => _currentState != null;
        public bool BlockMovement => _currentState != null && _currentState.BlockMovement;

        public void ChangeState(AbilityState newState)
        {
            if (newState == null)
                throw new ArgumentNullException(nameof(newState));

            if (ReferenceEquals(_currentState, newState))
                return;

            var version = ++_transitionVersion;
            var previousState = _currentState;
            _currentState = null;
            previousState?.Exit();

            if (_transitionVersion != version)
                return;

            _currentState = newState;
            newState.Enter();
        }

        public void Cancel()
        {
            if (_currentState != null && _currentState.CanBeCanceled)
                End(AbilityEndReason.Canceled);
        }

        public void Interrupt()
        {
            if (_currentState != null && _currentState.CanBeInterrupted)
                End(AbilityEndReason.Interrupted);
        }

        public void Complete()
        {
            End(AbilityEndReason.Completed);
        }

        public void Update()
        {
            var state = _currentState;
            state?.Update();
        }

        public void OnAnimationEvent(string eventName)
        {
            _currentState?.OnAnimationEvent(eventName);
        }

        private void End(AbilityEndReason reason)
        {
            var state = _currentState;
            if (state == null)
                return;

            _currentState = null;
            _transitionVersion++;

            try
            {
                state.Exit();
            }
            finally
            {
                Ended?.Invoke(reason);
            }
        }
    }
}
