using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityWarmupStateStrategyFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;

        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityWarmupRuntime(data, context);
        }
    }
}
