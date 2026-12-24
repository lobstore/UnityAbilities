using LOGIYGames.Timers;

namespace LOGIYGames.Abilities
{
    public abstract class ModuleRuntime
    {
        private readonly AbilityStateStrategyModuleTriggerData _data;
        private bool _executed;
        private bool _isEntered;

        protected StopwatchTimer Timer { get; }
        protected AbilityContext Context { get; }

        protected ModuleRuntime(AbilityContext context, ModuleData data)
        {
            _data = data?.baseData ?? new AbilityStateStrategyModuleTriggerData();
            Context = context;
            Timer = new StopwatchTimer();
        }

        public virtual void Enter()
        {
            if (_isEntered)
                throw new System.InvalidOperationException("A module runtime cannot be entered twice.");

            _executed = false;
            _isEntered = true;
            Timer.Start();

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnStrategyEnter)
                ExecuteOnce();
        }

        public virtual void Exit()
        {
            if (!_isEntered)
                return;

            _isEntered = false;
            Timer.Stop();

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnStrategyExit)
                ExecuteOnce();
        }

        /// <summary>
        /// Rolls back a partially entered module without firing its normal
        /// OnStrategyExit trigger.
        /// </summary>
        public virtual void AbortEnter()
        {
            if (!_isEntered)
                return;

            _isEntered = false;
            _executed = true;
            try
            {
                Timer.Stop();
            }
            finally
            {
                OnAbortEnter();
            }
        }

        protected virtual void OnAbortEnter() { }

        public virtual void Update()
        {
            if (!_isEntered)
                return;

            if (_data.TriggerType == AbilityStateStrategyModuleTriggerData.AbilityStateStrategyModuleTrigger.OnTime &&
                Timer.CurrentTime >= _data.TriggerTime)
            {
                ExecuteOnce();
            }
        }

        public virtual void OnAnimationEvent(string eventName)
        {
            if (!_isEntered)
                return;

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
