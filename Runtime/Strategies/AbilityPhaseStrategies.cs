namespace LOGIYGames.Abilities
{

    public sealed class AbilityWarmupRuntime : AbilityStateStrategyRuntime
    {
        public AbilityWarmupRuntime(AbilityStateData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            TransitionTo(Context.AbilityDefinition.Targeting);
        }
    }

    public sealed class AbilityCastingRuntime : AbilityStateStrategyRuntime
    {
        public AbilityCastingRuntime(AbilityStateData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            TransitionTo(Context.AbilityDefinition.Release);
        }
    }

    public sealed class AbilityReleaseRuntime : AbilityStateStrategyRuntime
    {
        public AbilityReleaseRuntime(AbilityStateData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            if (Context.AbilityDefinition.AbilityData.IsPassive)
                TransitionTo(Context.AbilityDefinition.Targeting);
            else
                TransitionTo(Context.AbilityDefinition.Finalize);
        }
    }

    public sealed class AbilityFinalizeRuntime : AbilityStateStrategyRuntime
    {
        public AbilityFinalizeRuntime(AbilityStateData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            Context.StateMachine.Complete();
        }
    }
}
