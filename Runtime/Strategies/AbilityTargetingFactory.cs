using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityTargetingFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;

        public override string ValidationError =>
            data == null ? "Targeting state data is not configured." : data.GetValidationError();

        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            if (data == null)
                throw new InvalidOperationException("Targeting state data is not configured.");

            return new AbilityTargetingRuntime(data, context);
        }
    }

    public sealed class AbilityTargetingRuntime : AbilityStateStrategyRuntime
    {
        public AbilityTargetingRuntime(AbilityStateData data, AbilityContext context)
            : base(data, context) { }

        protected override void TransitionRules()
        {
            TransitionTo(Context.AbilityDefinition.Casting);
        }
    }
}