using System;
using LOGIYGames.Timers;

namespace LOGIYGames.Abilities
{
    public abstract class ModuleRuntime
    {
        private readonly AbilityStateStrategyModuleTriggerData _data;
        private bool _executed;
        private bool _isActive;

        protected StopwatchTimer Timer { get; }
        protected AbilityContext Context { get; }

        protected ModuleRuntime(AbilityContext context, ModuleData data)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            _data = data?.baseData ?? throw new ArgumentNullException(nameof(data), "Module trigger data is required.");
            Timer = new StopwatchTimer();
        }

        public virtual void Enter()
        {
            if (_isActive)
                return;

            _isActive = true;
            _executed = false;
            Timer.Start();

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnStrategyEnter)
                ExecuteOnce();
        }

        public virtual void Exit()
        {
            if (!_isActive)
                return;

            _isActive = false;
            Timer.Stop();

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnStrategyExit)
                ExecuteOnce();
        }

        public virtual void Update()
        {
            if (_isActive &&
                _data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnTime &&
                Timer.CurrentTime >= _data.TriggerTime)
            {
                ExecuteOnce();
            }
        }

        public virtual void OnAnimationEvent(string eventName)
        {
            if (_isActive &&
                _data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnAnimationEvent &&
                eventName == _data.AnimationEventName)
            {
                ExecuteOnce();
            }
        }

        private void ExecuteOnce()
        {
            if (_executed)
                return;

            _executed = true;
            Execute();
        }

        protected abstract void Execute();
    }
}