using LOGIYGames.Timers;
using System;
using System.Collections.Generic;

namespace LOGIYGames.Abilities
{
    public abstract class AbilityStateStrategyRuntime : IDisposable
    {
        private readonly List<ModuleRuntime> _modules = new List<ModuleRuntime>();
        private bool _animationExitTriggered;
        private bool _isEntered;
        private bool _isDisposed;

        protected AbilityStateData Data { get; }
        protected AbilityContext Context { get; }
        public CountdownTimer DurationTimer { get; }
        public bool CanBeCanceled => Data.CanBeCanceled;
        public bool CanBeInterrupted => Data.CanBeInterrupted;

        protected AbilityStateStrategyRuntime(AbilityStateData data, AbilityContext context)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data));
            Context = context ?? throw new ArgumentNullException(nameof(context));

            string validationError = Data.GetValidationError();
            if (!string.IsNullOrEmpty(validationError))
                throw new ArgumentException(validationError, nameof(data));

            DurationTimer = new CountdownTimer(Data.Duration);

            if (Data.Modules == null)
                return;

            try
            {
                foreach (ModuleDefinition moduleDefinition in Data.Modules)
                {
                    ModuleRuntime module = moduleDefinition.Create(Context);
                    if (module == null)
                        throw new InvalidOperationException(
                            $"Module definition '{moduleDefinition.GetType().Name}' returned a null runtime.");

                    _modules.Add(module);
                }
            }
            catch (Exception creationException)
            {
                List<Exception> exceptions = new List<Exception> { creationException };

                for (int i = _modules.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        _modules[i].Dispose();
                    }
                    catch (Exception cleanupException)
                    {
                        exceptions.Add(cleanupException);
                    }
                }

                _modules.Clear();

                if (exceptions.Count > 1)
                    throw new AggregateException("Creating an ability phase failed and created modules could not all be disposed.", exceptions);

                throw;
            }
        }

        public virtual void Enter()
        {
            ThrowIfDisposed();

            if (_isEntered)
                return;

            _isEntered = true;
            _animationExitTriggered = false;
            DurationTimer.Start();

            foreach (ModuleRuntime module in _modules)
            {
                module.Enter();
                if (!Context.StateMachine.IsCurrent(this))
                    return;
            }
        }

        public virtual void Exit()
        {
            if (!_isEntered)
                return;

            _isEntered = false;
            DurationTimer.Stop();

            List<Exception> exceptions = null;
            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                try
                {
                    _modules[i].Exit();
                }
                catch (Exception exception)
                {
                    if (exceptions == null)
                        exceptions = new List<Exception>();
                    exceptions.Add(exception);
                }
            }

            if (exceptions != null)
                throw new AggregateException("One or more ability modules failed to exit cleanly.", exceptions);
        }

        public virtual void Update()
        {
            if (!_isEntered || !Context.StateMachine.IsCurrent(this))
                return;

            foreach (ModuleRuntime module in _modules)
            {
                module.Update();
                if (!Context.StateMachine.IsCurrent(this))
                    return;
            }

            if (CanExit())
                TransitionRules();
        }

        public virtual void OnAnimationEvent(string eventName)
        {
            if (!_isEntered)
                return;

            if (Data.ExitType == AbilityStateData.AbilityStateStrategyExitType.OnAnimationEvent &&
                string.Equals(eventName, Data.AnimationExitEvent, StringComparison.Ordinal))
            {
                _animationExitTriggered = true;
            }

            foreach (ModuleRuntime module in _modules)
            {
                module.OnAnimationEvent(eventName);
                if (!Context.StateMachine.IsCurrent(this))
                    return;
            }
        }

        public virtual void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            List<Exception> exceptions = null;
            try
            {
                Exit();
            }
            catch (Exception exception)
            {
                exceptions = new List<Exception> { exception };
            }

            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                try
                {
                    _modules[i].Dispose();
                }
                catch (Exception exception)
                {
                    if (exceptions == null)
                        exceptions = new List<Exception>();
                    exceptions.Add(exception);
                }
            }

            _modules.Clear();

            if (exceptions != null)
                throw new AggregateException("Ability phase cleanup failed.", exceptions);
        }

        protected virtual bool CanExit()
        {
            switch (Data.ExitType)
            {
                case AbilityStateData.AbilityStateStrategyExitType.OnTime:
                    return DurationTimer.IsFinished;
                case AbilityStateData.AbilityStateStrategyExitType.OnAnimationEvent:
                    return _animationExitTriggered;
                case AbilityStateData.AbilityStateStrategyExitType.Custom:
                    return CustomExitRules();
                default:
                    return false;
            }
        }

        protected virtual bool CustomExitRules() => false;
        public virtual bool BlockMovement() => Data.BlockMovement;

        protected void TransitionTo(AbilityStateStrategyFactory nextDefinition)
        {
            if (nextDefinition == null)
                throw new InvalidOperationException(
                    $"The next phase after '{GetType().Name}' is not configured.");

            AbilityStateStrategyRuntime nextStrategy = nextDefinition.Create(Context);
            if (nextStrategy == null)
                throw new InvalidOperationException(
                    $"Phase factory '{nextDefinition.GetType().Name}' returned a null runtime.");

            AbilityState nextState = new AbilityState(nextStrategy);
            try
            {
                Context.StateMachine.ChangeState(nextState);
            }
            catch
            {
                nextState.Dispose();
                throw;
            }
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(GetType().Name);
        }

        protected abstract void TransitionRules();
    }
}