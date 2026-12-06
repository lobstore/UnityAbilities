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

        public event Action<AbilityEndReason> Ended;

        public AbilityState CurrentState => _currentState;
        public bool IsRunning => _currentState != null;
        public bool CanBeCanceled => _currentState != null && _currentState.CanBeCanceled;
        public bool CanBeInterrupted => _currentState != null && _currentState.CanBeInterrupted;
        public bool BlockMovement => _currentState != null && _currentState.BlockMovement;

        public void ChangeState(AbilityState newState)
        {
            if (newState == null)
                throw new ArgumentNullException(nameof(newState));

            if (ReferenceEquals(_currentState, newState))
                return;

            AbilityState previousState = _currentState;
            _currentState = null;
            previousState?.Exit();

            _currentState = newState;
            _currentState.Enter();
        }

        public bool TryInterrupt(AbilityState nextState)
        {
            if (!CanBeInterrupted || nextState == null)
                return false;

            Interrupt();
            return true;
        }

        public bool TryCancel()
        {
            if (!CanBeCanceled)
                return false;

            AbilityState previousState = _currentState;
            _currentState = null;
            previousState?.Exit();
            Ended?.Invoke(AbilityEndReason.Canceled);
            return true;
        }

        public void Update()
        {
            // A local snapshot makes the update safe when the strategy changes
            // the active state during its own Update call.
            AbilityState state = _currentState;
            state?.Update();
        }

        public void OnAnimationEvent(string eventName)
        {
            _currentState?.OnAnimationEvent(eventName);
        }

        public void Complete()
        {
            if (_currentState == null)
                return;

            AbilityState previousState = _currentState;
            _currentState = null;
            previousState.Exit();
            Ended?.Invoke(AbilityEndReason.Completed);
        }
        public void Interrupt()
        {
            if (_currentState == null)
                return;

            AbilityState previousState = _currentState;
            _currentState = null;
            previousState.Exit();
            Ended?.Invoke(AbilityEndReason.Interrupted);
        }
    }
}
