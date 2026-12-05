using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityWarmupStateStrategyDefinition : AbilityStateStrategyDefinition
    {
        public override AbilityStateStrategyRuntime Create(AbilityContext context) =>
            new AbilityWarmupStateStrategyRuntime(data, context);
    }

    public sealed class AbilityWarmupStateStrategyRuntime : AbilityStateStrategyRuntime
    {
        public AbilityWarmupStateStrategyRuntime(AbilityStateStrategyData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            TransitionTo(Context.AbilityDefinition.Targeting);
        }
    }

    [Serializable]
    public sealed class AbilityTargetingStateStrategyDefinition : AbilityStateStrategyDefinition
    {
        public override AbilityStateStrategyRuntime Create(AbilityContext context) =>
            new AbilityTargetingStateStrategyRuntime(data, context);
    }

    public sealed class AbilityTargetingStateStrategyRuntime : AbilityStateStrategyRuntime
    {
        private AbilityTargetingStrategyRuntime _targeting;
        private bool _targetingCompleted;

        public AbilityTargetingStateStrategyRuntime(AbilityStateStrategyData data, AbilityContext context)
            : base(data, context)
        {
        }

        public override void Enter()
        {
            base.Enter();

            AbilityTargetingStrategyDefinition definition =
                Context.AbilityDefinition.TargetingStrategy ?? new SelfTargetingDefinition();

            _targeting = definition.Create(Context);
            _targetingCompleted = false;

            if (_targeting == null)
            {
                Context.StateMachine.TryCancel();
                return;
            }

            _targeting.Enter();
        }

        public override void Exit()
        {
            _targeting?.Exit();
            base.Exit();
        }

        protected override bool CanExit()
        {
            if (Context.InputProvider != null && Context.InputProvider.IsTargetCanceled)
            {
                Context.StateMachine.TryCancel();
                return false;
            }

            if (_targetingCompleted)
                return true;

            if (_targeting == null)
                return false;

            AbilityTargetingStatus status = _targeting.Update();
            if (status == AbilityTargetingStatus.Canceled)
            {
                Context.StateMachine.TryCancel();
                return false;
            }

            _targetingCompleted = status == AbilityTargetingStatus.Completed;
            return _targetingCompleted;
        }

        protected override void TransitionRules()
        {
            if (_targetingCompleted)
                TransitionTo(Context.AbilityDefinition.Casting);
        }
    }

    [Serializable]
    public sealed class AbilityCastingStateStrategyDefinition : AbilityStateStrategyDefinition
    {
        public override AbilityStateStrategyRuntime Create(AbilityContext context) =>
            new AbilityCastingStateStrategyRuntime(data, context);
    }

    public sealed class AbilityCastingStateStrategyRuntime : AbilityStateStrategyRuntime
    {
        public AbilityCastingStateStrategyRuntime(AbilityStateStrategyData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            TransitionTo(Context.AbilityDefinition.Release);
        }
    }

    [Serializable]
    public sealed class AbilityReleaseStateStrategyDefinition : AbilityStateStrategyDefinition
    {
        public override AbilityStateStrategyRuntime Create(AbilityContext context) =>
            new AbilityReleaseStateStrategyRuntime(data, context);
    }

    public sealed class AbilityReleaseStateStrategyRuntime : AbilityStateStrategyRuntime
    {
        public AbilityReleaseStateStrategyRuntime(AbilityStateStrategyData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            if (Context.AbilityDefinition.AbilityData.IsPassive)
                TransitionTo(Context.AbilityDefinition.Targeting);
            else
                TransitionTo(Context.AbilityDefinition.Finalize);
        }
    }

    [Serializable]
    public sealed class AbilityFinalizeStateStrategyDefinition : AbilityStateStrategyDefinition
    {
        public override AbilityStateStrategyRuntime Create(AbilityContext context) =>
            new AbilityFinalizeStateStrategyRuntime(data, context);
    }

    public sealed class AbilityFinalizeStateStrategyRuntime : AbilityStateStrategyRuntime
    {
        public AbilityFinalizeStateStrategyRuntime(AbilityStateStrategyData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            Context.StateMachine.Complete();
        }
    }
}
