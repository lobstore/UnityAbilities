using System.Collections.Generic;
using LOGIYGames.Timers;

namespace LOGIYGames.Abilities
{
    public abstract class AbilityStateStrategyRuntime
    {
        private readonly List<AbilityStateStrategyModuleRuntime> _modules = new List<AbilityStateStrategyModuleRuntime>();

        private bool _animationExitTriggered;

        protected AbilityStateStrategyData Data { get; }
        protected AbilityContext Context { get; }
        public CountdownTimer DurationTimer { get; }

        protected AbilityStateStrategyRuntime(AbilityStateStrategyData data, AbilityContext context)
        {
            Data = data;
            Context = context;
            DurationTimer = new CountdownTimer(data.Duration);

            if (data.Modules == null)
                return;

            foreach (AbilityStateStrategyModuleDefinition moduleDefinition in data.Modules)
            {
                if (moduleDefinition == null)
                    continue;

                AbilityStateStrategyModuleRuntime module = moduleDefinition.Create(context);
                if (module != null)
                    _modules.Add(module);
            }
        }

        public virtual void Enter()
        {
            _animationExitTriggered = false;
            DurationTimer.Start();

            foreach (AbilityStateStrategyModuleRuntime module in _modules)
            {
                module.Enter();
            }
        }

        public virtual void Exit()
        {
            DurationTimer.Stop();

            foreach (AbilityStateStrategyModuleRuntime module in _modules)
                module.Exit();
        }

        public virtual void Update()
        {

            // Run timed modules before checking the strategy timeout, so a module
            // scheduled for the final frame is not skipped.
            foreach (AbilityStateStrategyModuleRuntime module in _modules)
            {
                module.Update();
            }

            if (CanExit())
                TransitionRules();
        }

        public virtual void OnAnimationEvent(string eventName)
        {

            if (Data.ExitType == AbilityStateStrategyData.AbilityStateStrategyExitType.OnAnimationEvent &&
                eventName == Data.AnimationExitEvent)
            {
                _animationExitTriggered = true;
            }

            foreach (AbilityStateStrategyModuleRuntime module in _modules)
            {
                module.OnAnimationEvent(eventName);
            }
        }

        protected virtual bool CanExit()
        {
            switch (Data.ExitType)
            {
                case AbilityStateStrategyData.AbilityStateStrategyExitType.OnTime:
                    return DurationTimer.IsFinished;

                case AbilityStateStrategyData.AbilityStateStrategyExitType.OnAnimationEvent:
                    return _animationExitTriggered;

                default:
                    return false;
            }
        }

        public virtual bool CanBeInterrupted() => Data.CanBeInterrupted;
        public virtual bool CanBeCanceled() => Data.CanBeCanceled;

        protected void TransitionTo(AbilityStateStrategyDefinition nextDefinition)
        {
            if (nextDefinition == null)
            {
                Context.StateMachine.Finish();
                return;
            }

            AbilityStateStrategyRuntime nextStrategy = nextDefinition.Create(Context);
            if (nextStrategy == null)
            {
                Context.StateMachine.Finish();
                return;
            }

            Context.StateMachine.ChangeState(new AbilityState(nextStrategy));
        }

        protected abstract void TransitionRules();
    }
}
