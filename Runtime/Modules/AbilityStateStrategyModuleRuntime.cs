using LOGIYGames.Timers;

namespace LOGIYGames.Abilities
{
    public abstract class AbilityStateStrategyModuleRuntime
    {
        private readonly AbilityStateStrategyModuleTriggerData _data;
        private bool _executed;

        protected StopwatchTimer Timer { get; }
        protected AbilityContext Context { get; }

        protected AbilityStateStrategyModuleRuntime(AbilityContext context, AbilityStateStrategyModuleData data)
        {
            _data = data.triggerData;
            Context = context;
            Timer = new StopwatchTimer();
        }

        public virtual void Enter()
        {
            _executed = false;
            Timer.Start();

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnStrategyEnter)
                ExecuteOnce();
        }

        public virtual void Exit()
        {
            Timer.Stop();

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnStrategyExit)
                ExecuteOnce();
        }

        public virtual void Update()
        {
            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnTime &&
                Timer.CurrentTime >= _data.TriggerTime)
            {
                ExecuteOnce();
            }
        }

        public virtual void OnAnimationEvent(string eventName)
        {
            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnAnimationEvent &&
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
