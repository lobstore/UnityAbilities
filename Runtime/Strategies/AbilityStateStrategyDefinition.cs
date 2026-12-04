using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class AbilityStateStrategyDefinition
    {
        [SerializeField] protected AbilityStateStrategyData data;

        public AbilityStateStrategyData Data => data;

        public abstract AbilityStateStrategyRuntime Create(AbilityContext context);
    }
}
