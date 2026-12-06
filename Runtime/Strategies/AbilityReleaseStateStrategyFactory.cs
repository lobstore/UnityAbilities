using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityReleaseStateStrategyFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;
        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityReleaseRuntime(data, context);
        }
    }
}
