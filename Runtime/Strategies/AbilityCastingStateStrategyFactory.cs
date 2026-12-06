using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityCastingStateStrategyFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;
        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityCastingRuntime(data, context);
        }
    }
}
