using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityFinalizeFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;

        public override string ValidationError =>
            data == null ? "Finalize state data is not configured." : data.GetValidationError();

        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            if (data == null)
                throw new InvalidOperationException("Finalize state data is not configured.");

            return new AbilityFinalizeRuntime(data, context);
        }
    }
}