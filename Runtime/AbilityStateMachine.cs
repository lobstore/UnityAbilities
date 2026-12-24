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

    /// <summary>
    /// Owns the lifecycle of the currently active ability phase.
    /// Phase changes do not end the ability; only terminal operations raise Ended.
    /// </summary>
    public sealed class AbilityStateMachine : IDisposable
    {
        private AbilityState _currentState;
        private bool _isTransitioning;
        private bool _isDisposed;

        public event Action<AbilityEndReason> Ended;

        public AbilityState CurrentState => _currentState;
        public bool IsRunning => _currentState != null;
        public bool BlockMovement => _currentState != null && _currentState.BlockMovement;
        public bool IsDisposed => _isDisposed;

        public bool IsCurrent(AbilityStateStrategyRuntime strategy)
        {
            return strategy != null && ReferenceEquals(_currentState?.Strategy, strategy);
        }

        public void ChangeState(AbilityState newState)
        {
            ThrowIfDisposed();

            if (newState == null)
                throw new ArgumentNullException(nameof(newState));

            if (ReferenceEquals(_currentState, newState))
                return;

            if (_isTransitioning)
            {
                newState.Dispose();
                throw new InvalidOperationException("Ability state transitions cannot be nested.");
            }

            _isTransitioning = true;
            try
            {
                AbilityState previousState = _currentState;
                _currentState = null;

                try
                {
                    previousState?.Exit();
                }
                catch (Exception exitException)
                {
                    Exception cleanupException = null;
                    try
                    {
                        newState.Dispose();
                    }
                    catch (Exception exception)
                    {
                        cleanupException = exception;
                    }

                    Ended?.Invoke(AbilityEndReason.Failed);

                    if (cleanupException != null)
                    {
                        throw new AggregateException(
                            "The current phase failed to exit and the next phase failed to dispose.",
                            exitException,
                            cleanupException);
                    }

                    throw;
                }

                _currentState = newState;
                try
                {
                    newState.Enter();
                }
                catch (Exception enterException)
                {
                    _currentState = null;
                    Exception cleanupException = null;

                    try
                    {
                        newState.Dispose();
                    }
                    catch (Exception exception)
                    {
                        cleanupException = exception;
                    }

                    Ended?.Invoke(AbilityEndReason.Failed);

                    if (cleanupException != null)
                    {
                        throw new AggregateException(
                            "Entering an ability state failed and its cleanup also failed.",
                            enterException,
                            cleanupException);
                    }

                    throw;
                }
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        public void Cancel()
        {
            ThrowIfDisposed();

            if (_currentState == null || !_currentState.CanBeCanceled)
                return;

            EndCurrentState(AbilityEndReason.Canceled);
        }

        public void Interrupt()
        {
            ThrowIfDisposed();

            if (_currentState == null || !_currentState.CanBeInterrupted)
                return;

            EndCurrentState(AbilityEndReason.Interrupted);
        }

        public void Complete()
        {
            ThrowIfDisposed();
            EndCurrentState(AbilityEndReason.Completed);
        }

        public void Fail()
        {
            ThrowIfDisposed();
            EndCurrentState(AbilityEndReason.Failed);
        }

        public void Update()
        {
            ThrowIfDisposed();

            AbilityState state = _currentState;
            if (state == null)
                return;

            try
            {
                state.Update();
            }
            catch (Exception updateException)
            {
                try
                {
                    Fail();
                }
                catch (Exception cleanupException)
                {
                    throw new AggregateException(
                        "Ability update failed and the active phase could not be cleaned up.",
                        updateException,
                        cleanupException);
                }

                throw;
            }
        }

        public void OnAnimationEvent(string eventName)
        {
            ThrowIfDisposed();

            AbilityState state = _currentState;
            if (state == null)
                return;

            try
            {
                state.OnAnimationEvent(eventName);
            }
            catch (Exception eventException)
            {
                try
                {
                    Fail();
                }
                catch (Exception cleanupException)
                {
                    throw new AggregateException(
                        "Ability animation event handling failed and the active phase could not be cleaned up.",
                        eventException,
                        cleanupException);
                }

                throw;
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            if (_isTransitioning)
                throw new InvalidOperationException("Cannot dispose an ability state machine during a state transition.");

            try
            {
                EndCurrentState(AbilityEndReason.Canceled);
            }
            finally
            {
                _isDisposed = true;
                Ended = null;
            }
        }

        private void EndCurrentState(AbilityEndReason reason)
        {
            if (_currentState == null || _isTransitioning)
                return;

            AbilityState previousState = _currentState;
            _currentState = null;
            _isTransitioning = true;

            try
            {
                previousState.Exit();
            }
            catch
            {
                Ended?.Invoke(AbilityEndReason.Failed);
                throw;
            }
            finally
            {
                _isTransitioning = false;
            }

            Ended?.Invoke(reason);
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(AbilityStateMachine));
        }
    }
}