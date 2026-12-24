using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityCastingFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;

        public override string ValidationError =>
            data == null ? "Casting state data is not configured." : data.GetValidationError();

        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            if (data == null)
                throw new InvalidOperationException("Casting state data is not configured.");

            return new AbilityCastingRuntime(data, context);
        }
    }
}