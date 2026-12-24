using LOGIYGames.Timers;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public abstract class AbilityStateStrategyRuntime
    {
        private readonly List<ModuleRuntime> _modules = new List<ModuleRuntime>();
        private bool _animationExitTriggered;

        protected AbilityStateData Data { get; }
        protected AbilityContext Context { get; }
        public CountdownTimer DurationTimer { get; }

        protected AbilityStateStrategyRuntime(AbilityStateData data, AbilityContext context)
        {
            Data = data ?? new AbilityStateData
            {
                ExitType = AbilityStateData.AbilityStateStrategyExitType.OnTime,
                Duration = 0f
            };
            Context = context;
            DurationTimer = new CountdownTimer(Mathf.Max(0f, Data.Duration));

            if (Data.Modules == null)
                return;

            foreach (ModuleDefinition moduleDefinition in Data.Modules)
            {
                if (moduleDefinition == null)
                    continue;

                try
                {
                    ModuleRuntime module = moduleDefinition.Create(context);
                    if (module != null)
                        _modules.Add(module);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception, context != null ? context.Caster : null);
                }
            }
        }

        public virtual void Enter()
        {
            _animationExitTriggered = false;
            DurationTimer.Start();

            for (int i = 0; i < _modules.Count; i++)
            {
                try
                {
                    _modules[i].Enter();
                }
                catch
                {
                    // The failing module may already have acquired resources too.
                    try { _modules[i].Exit(); }
                    catch (Exception cleanupException) { Debug.LogException(cleanupException, Context != null ? Context.Caster : null); }

                    // A partially-entered phase must not keep earlier modules alive.
                    for (int j = i - 1; j >= 0; j--)
                    {
                        try { _modules[j].Exit(); }
                        catch (Exception cleanupException) { Debug.LogException(cleanupException, Context != null ? Context.Caster : null); }
                    }
                    throw;
                }
            }
        }

        public virtual void Exit()
        {
            DurationTimer.Stop();

            Exception firstException = null;
            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                try
                {
                    _modules[i].Exit();
                }
                catch (Exception exception)
                {
                    if (firstException == null)
                        firstException = exception;
                    else
                        Debug.LogException(exception, Context != null ? Context.Caster : null);
                }
            }

            if (firstException != null)
                throw firstException;
        }

        public virtual void Update()
        {
            foreach (ModuleRuntime module in _modules)
                module.Update();

            if (CanExit())
                TransitionRules();
        }

        public virtual void OnAnimationEvent(string eventName)
        {
            if (Data.ExitType == AbilityStateData.AbilityStateStrategyExitType.OnAnimationEvent &&
                eventName == Data.AnimationExitEvent)
            {
                _animationExitTriggered = true;
            }

            foreach (ModuleRuntime module in _modules)
                module.OnAnimationEvent(eventName);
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

        public virtual bool CanBeInterrupted() => Data.CanBeInterrupted;
        public virtual bool CanBeCanceled() => Data.CanBeCanceled;
        public virtual bool BlockMovement() => Data.BlockMovement;

        protected void TransitionTo(AbilityStateStrategyFactory nextDefinition)
        {
            if (nextDefinition == null)
            {
                Context.StateMachine.Complete();
                return;
            }

            AbilityStateStrategyRuntime nextStrategy;
            try
            {
                nextStrategy = nextDefinition.Create(Context);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, Context != null ? Context.Caster : null);
                Context.StateMachine.Fail();
                return;
            }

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
