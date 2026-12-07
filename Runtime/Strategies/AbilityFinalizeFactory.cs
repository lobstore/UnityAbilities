using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityFinalizeFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;
        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityFinalizeRuntime(data, context);
        }
    }
}
