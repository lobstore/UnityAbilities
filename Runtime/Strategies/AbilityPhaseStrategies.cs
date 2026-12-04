using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityWarmupStateStrategyDefinition : AbilityStateStrategyDefinition
    {
        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityWarmupStateStrategyRuntime(data, context);
        }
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
        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityTargetingStateStrategyRuntime(data, context);
        }
    }

    public sealed class AbilityTargetingStateStrategyRuntime : AbilityStateStrategyRuntime
    {
        public AbilityTargetingStateStrategyRuntime(AbilityStateStrategyData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            TransitionTo(Context.AbilityDefinition.Casting);
        }
    }

    [Serializable]
    public sealed class AbilityCastingStateStrategyDefinition : AbilityStateStrategyDefinition
    {
        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityCastingStateStrategyRuntime(data, context);
        }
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
        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityReleaseStateStrategyRuntime(data, context);
        }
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
        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityFinalizeStateStrategyRuntime(data, context);
        }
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
