using System;
using LOGIYGames.Timers;

namespace LOGIYGames.Abilities
{
    public abstract class ModuleRuntime : IDisposable
    {
        private readonly AbilityStateStrategyModuleTriggerData _data;
        private bool _executed;
        private bool _isEntered;
        private bool _isDisposed;

        protected StopwatchTimer Timer { get; }
        protected AbilityContext Context { get; }

        protected ModuleRuntime(AbilityContext context, ModuleData data)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            _data = data.baseData ?? throw new ArgumentException(
                "Module trigger configuration is required.", nameof(data));

            string validationError = _data.GetValidationError();
            if (!string.IsNullOrEmpty(validationError))
                throw new ArgumentException(validationError, nameof(data));

            Timer = new StopwatchTimer();
        }

        public virtual void Enter()
        {
            ThrowIfDisposed();

            if (_isEntered)
                return;

            _isEntered = true;
            _executed = false;
            Timer.Start();

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnStrategyEnter)
                ExecuteOnce();
        }

        public virtual void Exit()
        {
            if (!_isEntered)
                return;

            Timer.Stop();
            try
            {
                if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnStrategyExit)
                    ExecuteOnce();
            }
            finally
            {
                _isEntered = false;
            }
        }

        public virtual void Update()
        {
            if (!_isEntered || _executed)
                return;

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnTime &&
                Timer.CurrentTime >= _data.TriggerTime)
            {
                ExecuteOnce();
            }
        }

        public virtual void OnAnimationEvent(string eventName)
        {
            if (!_isEntered || _executed)
                return;

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnAnimationEvent &&
                string.Equals(eventName, _data.AnimationEventName, StringComparison.Ordinal))
            {
                ExecuteOnce();
            }
        }

        public virtual void Dispose()
        {
            if (_isDisposed)
                return;

            bool needsExit = _isEntered;
            _isDisposed = true;

            if (needsExit)
                Exit();
        }

        private void ExecuteOnce()
        {
            if (_executed)
                return;

            _executed = true;
            Execute();
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(GetType().Name);
        }

        protected abstract void Execute();
    }
}