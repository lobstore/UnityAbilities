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

            try
            {
                previousState?.Exit();
            }
            catch
            {
                Ended?.Invoke(AbilityEndReason.Failed);
                throw;
            }

            _currentState = newState;
            try
            {
                _currentState.Enter();
            }
            catch
            {
                _currentState = null;
                Ended?.Invoke(AbilityEndReason.Failed);
                throw;
            }
        }

        /// <summary>
        /// Interrupt the current phase and enter the supplied replacement state.
        /// This is a phase transition, not the end of the whole ability execution.
        /// Use Interrupt() to terminate the execution itself.
        /// </summary>
        public bool TryInterrupt(AbilityState nextState)
        {
            if (!CanBeInterrupted || nextState == null)
                return false;

            ChangeState(nextState);
            return true;
        }

        public bool TryCancel()
        {
            if (!CanBeCanceled)
                return false;

            AbilityState previousState = _currentState;
            _currentState = null;

            try
            {
                previousState?.Exit();
            }
            catch
            {
                Ended?.Invoke(AbilityEndReason.Failed);
                throw;
            }

            Ended?.Invoke(AbilityEndReason.Canceled);
            return true;
        }

        public void Update()
        {
            // A local snapshot keeps updates safe when a strategy changes state
            // during its own Update call.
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

            try
            {
                previousState.Exit();
            }
            catch
            {
                Ended?.Invoke(AbilityEndReason.Failed);
                throw;
            }

            Ended?.Invoke(AbilityEndReason.Completed);
        }

        public void Interrupt()
        {
            if (_currentState == null)
                return;

            AbilityState previousState = _currentState;
            _currentState = null;

            try
            {
                previousState.Exit();
            }
            catch
            {
                Ended?.Invoke(AbilityEndReason.Failed);
                throw;
            }

            Ended?.Invoke(AbilityEndReason.Interrupted);
        }

        public void Fail()
        {
            if (_currentState == null)
                return;

            AbilityState previousState = _currentState;
            _currentState = null;

            try
            {
                previousState.Exit();
            }
            catch (Exception cleanupException)
            {
                // Keep the failure terminal even when cleanup itself fails.
                Ended?.Invoke(AbilityEndReason.Failed);
                throw cleanupException;
            }

            Ended?.Invoke(AbilityEndReason.Failed);
        }
    }
}
