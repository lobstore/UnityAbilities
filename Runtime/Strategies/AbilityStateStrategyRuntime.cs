using LOGIYGames.Timers;
using System;
using System.Collections.Generic;

namespace LOGIYGames.Abilities
{
    public abstract class AbilityStateStrategyRuntime
    {
        private readonly List<ModuleRuntime> _modules = new List<ModuleRuntime>();
        private bool _animationExitTriggered;
        private bool _isActive;

        protected AbilityStateData Data { get; }
        protected AbilityContext Context { get; }
        public CountdownTimer DurationTimer { get; }

        public bool CanBeCanceled => Data.CanBeCanceled;
        public bool CanBeInterrupted => Data.CanBeInterrupted;

        protected AbilityStateStrategyRuntime(AbilityStateData data, AbilityContext context)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data));
            Context = context ?? throw new ArgumentNullException(nameof(context));
            DurationTimer = new CountdownTimer(data.Duration);

            if (data.Modules == null)
                return;

            _modules.Capacity = data.Modules.Count;
            foreach (var definition in data.Modules)
            {
                if (definition == null)
                    continue;

                var module = definition.Create(context);
                if (module != null)
                    _modules.Add(module);
            }
        }

        public virtual void Enter()
        {
            if (_isActive)
                return;

            _isActive = true;
            _animationExitTriggered = false;
            DurationTimer.Start();

            foreach (var module in _modules)
            {
                module.Enter();
                if (!_isActive)
                    return;
            }
        }

        public virtual void Exit()
        {
            if (!_isActive)
                return;

            _isActive = false;
            DurationTimer.Stop();

            foreach (var module in _modules)
                module.Exit();
        }

        public virtual void Update()
        {
            if (!_isActive)
                return;

            foreach (var module in _modules)
            {
                module.Update();
                if (!_isActive)
                    return;
            }

            if (CanExit())
                TransitionRules();
        }

        public virtual void OnAnimationEvent(string eventName)
        {
            if (!_isActive)
                return;

            if (Data.ExitType == AbilityStateData.AbilityStateStrategyExitType.OnAnimationEvent &&
                eventName == Data.AnimationExitEvent)
            {
                _animationExitTriggered = true;
            }

            foreach (var module in _modules)
            {
                module.OnAnimationEvent(eventName);
                if (!_isActive)
                    return;
            }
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

        protected virtual bool CustomExitRules()
        {
            return false;
        }

        public virtual bool BlockMovement()
        {
            return Data.BlockMovement;
        }

        protected void TransitionTo(AbilityStateStrategyFactory nextDefinition)
        {
            var nextStrategy = nextDefinition?.Create(Context);
            if (nextStrategy == null)
            {
                Context.StateMachine.Complete();
                return;
            }

            Context.StateMachine.ChangeState(new AbilityState(nextStrategy));
        }

        protected abstract void TransitionRules();
    }
}
