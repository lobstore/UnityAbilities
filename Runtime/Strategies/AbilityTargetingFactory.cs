using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityTargetingFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;

        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityTargetingRuntime(data, context);
        }
    }
    public sealed class AbilityTargetingRuntime : AbilityStateStrategyRuntime
    {

        public AbilityTargetingRuntime(AbilityStateData data, AbilityContext context) : base(data, context) { }

        protected override void TransitionRules()
        {
            TransitionTo(Context.AbilityDefinition.Casting);
        }
    }
}
